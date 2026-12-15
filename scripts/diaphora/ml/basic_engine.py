#!/usr/bin/python

__all__ = ["ML_AVAILABLE", "get_model_comparison_data", "load_ml_model"]

import json

from collections import OrderedDict

try:
  from cdifflib import CSequenceMatcher as SequenceMatcher # type: ignore
except ImportError:
  from difflib import SequenceMatcher

import diaphora_config as config

try:
  import joblib
  import sklearn
  import pandas as pd

  ML_AVAILABLE = True
except ImportError:
  class pd:
    DataFrame = None

  if config.SHOW_IMPORT_WARNINGS:
    print("WARNING: scikit-learn, numpy, joblib and pandas python libraries are required to use ML models.")
    print("INFO: Alternatively, you can silence this warning by changing the value of SHOW_IMPORT_WARNINGS in diaphora_config.py.")
  ML_AVAILABLE = False

#-------------------------------------------------------------------------------
INVALID_SCORE = -1
INVALID_VALUE = -2

DATA_FRAME_FIELDS = [
  'cpu', 'arch', 'ratio', 'nodes', 'min_nodes', 'max_nodes', 'edges',
  'min_edges', 'max_edges', 'pseudocode_primes', 'strongly_connected',
  'min_strongly_connected', 'max_strongly_connected', 'strongly_connected_spp',
  'loops', 'min_loops', 'max_loops', 'constants', 'source_file'
]

FIELDS = ["nodes", "edges", "indegree", "outdegree", "cc",
  "primes_value", "clean_pseudo", "pseudocode_primes", "strongly_connected",
  "strongly_connected_spp", "loops", "constants", "source_file"
]

NUM_FIELDS = ["nodes", "edges", "indegree", "outdegree", "cc",
  "strongly_connected", "loops"
]

#-------------------------------------------------------------------------------
class COutputRow:
  def __init__(self):
    self.good = 0
    self.name = None
    self.values = OrderedDict()
  
  def __str__(self):
    return f"Good {self.good} Name {self.name} Values {self.values}"

  def __repr__(self):
    return self.__str__()

#-------------------------------------------------------------------------------
def int_compare_ratio(value1 : int, value2 : int) -> float:
  """
  Get a similarity ratio for two integers.
  """
  if value1 + value2 == 0:
    val = 1.0
  else:
    val = 1 - ( abs(value1 - value2) / max(value1, value2) )
  return val

#-------------------------------------------------------------------------------
def quick_ratio(buf1 : str, buf2 : str) -> float:
  """
  Call SequenceMatcher.quick_ratio() to get a comparison ratio.
  """
  if buf1 is None or buf2 is None or buf1 == "" or buf2 == "":
    return 0

  if buf1 == buf2:
    return 1.0

  s1 = buf1.lower().split('\n')
  s2 = buf2.lower().split('\n')
  seq = SequenceMatcher(None, s1, s2)
  return seq.ratio()

#-------------------------------------------------------------------------------
def compare_list(value1 : str, value2 : str) -> float:
  s1 = set( json.loads(value1) )
  s2 = set( json.loads(value2) )
  val = 0.0
  if len(s1) == 0 or len(s2) == 0:
    val = INVALID_SCORE
  else:
    inter = len(s1.intersection(s2))
    maxs  = max(len(s1), len(s2))
    val = (inter * 100) / maxs
    val /= 100
  return val

#-------------------------------------------------------------------------------
def compare_row(d : dict, same_binary : bool) -> COutputRow:

  test_ratio = 0.0
  total_fields = 0

  out = COutputRow()
  out.good = same_binary and d["ea1"] == d["ea2"]
  out.name = f'{d["name1"]} - {d["name2"]}'
  out.values["name"] = int(out.good)
  out.values["ratio"] = 0

  for field in FIELDS:
    if field == "name":
      continue

    val1 = d[f"{field}1"]
    val2 = d[f"{field}2"]

    tmp = 0.0
    if type(val1) is int and type(val2) is int:
      tmp = int_compare_ratio(val1, val2)
    elif type(val1) is str and type(val2) is str:
      if val1.startswith("["):
        tmp = compare_list(val1, val2)
      else:
        tmp = quick_ratio(val1, val2)
    elif val1 is None or val2 is None:
      tmp = INVALID_VALUE
    else:
      raise Exception("wut?")

    total_fields += 1
    test_ratio += tmp

    out.values[field] = tmp
    if field in NUM_FIELDS:
      v1 = val1 if val1 is not None else INVALID_VALUE
      v2 = val2 if val2 is not None else INVALID_VALUE
      out.values[f"min_{field}"] = min(v1, v2)
      out.values[f"max_{field}"] = max(v1, v2)

  out.values["ratio"] = test_ratio / total_fields
  return out

#-------------------------------------------------------------------------------
def _upgrade_tree_nodes(nodes, node_dtype):
  """
  Upgrade a Tree node ndarray pickled by an older scikit-learn to the node
  dtype expected by the installed one (1.10+ added left_cat_bitset and
  split_kind fields).
  """
  import numpy as np

  if not isinstance(nodes, np.ndarray) or not nodes.dtype.names:
    return nodes
  if all(name in nodes.dtype.names for name in node_dtype.names):
    return nodes
  if 'left_child' not in nodes.dtype.names:
    return nodes

  upgraded = np.zeros(nodes.shape[0], dtype=node_dtype)
  for name in nodes.dtype.names:
    if name in upgraded.dtype.names:
      upgraded[name] = nodes[name]
  if 'split_kind' in upgraded.dtype.names and 'split_kind' not in nodes.dtype.names:
    # Older pickles have only numerical splits and leaves.
    upgraded['split_kind'] = np.where(nodes['left_child'] < 0, np.int8(-1), np.int8(0))
  return upgraded


def _load_model_compat(path):
  """
  Load a joblib-pickled model whose Tree node array has an older dtype by
  converting the pickled arrays on the fly (sklearn 1.10+ cannot unpickle
  models trained with 1.8/1.9 natively).
  """
  import pickle
  import warnings

  import numpy as np
  import sklearn.tree._tree as _tree
  from joblib import numpy_pickle as _jnp

  real_tree = _tree.Tree
  node_dtype = np.dtype(_tree.NODE_DTYPE)

  def tree_ctor(*args):
    if len(args) >= 4:
      return real_tree(*args)
    try:
      return real_tree(*args)
    except TypeError:
      n_features, n_classes, n_outputs = args[:3]
      n_categories = np.full(n_features, -1, dtype=np.intp)
      return real_tree(n_features, n_classes, n_outputs, n_categories)

  class CompatUnpickler(_jnp.NumpyUnpickler):
    def load_build(self):
      if len(self.stack) >= 2:
        obj, state = self.stack[-2], self.stack[-1]
        if isinstance(obj, real_tree) and isinstance(state, dict) and 'nodes' in state:
          upgraded = _upgrade_tree_nodes(state['nodes'], node_dtype)
          if upgraded is not state['nodes']:
            state = dict(state)
            state['nodes'] = upgraded
            self.stack[-1] = state
      super().load_build()
    dispatch = _jnp.NumpyUnpickler.dispatch.copy()
    dispatch[pickle.BUILD[0]] = load_build

  with open(path, 'rb') as f:
    with _jnp._validate_fileobject_and_memmap(f, path, None) as (file_handle, _):
      unpickler = CompatUnpickler(path, file_handle, True, mmap_mode=None)
      _tree.Tree = tree_ctor
      try:
        with warnings.catch_warnings():
          warnings.simplefilter("ignore")
          model = unpickler.load()
      finally:
        _tree.Tree = real_tree

  # Newer scikit-learn expects this fitted attribute when predicting.
  if hasattr(model, "tree_") and not hasattr(model, "is_categorical_"):
    model.is_categorical_ = None
  # Новые версии sklearn добавляют параметры конструктора (1.10:
  # categorical_features) - без атрибута падают repr/get_params.
  try:
    import inspect
    for name, param in inspect.signature(type(model).__init__).parameters.items():
      if name != "self" and not hasattr(model, name) and param.default is not inspect.Parameter.empty:
        setattr(model, name, param.default)
  except Exception:
    pass
  return model


def load_ml_model(path : str):
  """
  Load the trained ML model. Falls back to a compatibility loader when the
  model pickle was created by an older scikit-learn version.
  """
  import joblib

  try:
    return joblib.load(path)
  except Exception as first_error:
    try:
      return _load_model_compat(path)
    except Exception:
      raise first_error


def get_model_comparison_data(d : dict, same_arch : bool) -> pd.DataFrame:
  ret = compare_row(d, False)
  ret.values["cpu"] = same_arch
  ret.values["arch"] = same_arch

  df = pd.DataFrame([ret.values])
  return df.loc[:,DATA_FRAME_FIELDS]
