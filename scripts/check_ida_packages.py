"""
IDAPython-скрипт проверки пакетов Python, нужных эвристикам Diaphora
(scripts/diaphora/requirements.txt: cdifflib, scikit-learn, joblib, pandas, numpy).
Запускается через idat.exe -A -t -Scheck_ida_packages.py "out=<путь>" -L<лог>

Результат пишется в JSON-файл (stdout idat при перенаправлении пуст), затем
idc.qexit(). Схема:
    {"ok": true/false, "error": "...",           # только при ok=false
     "python": "...", "python_version": "3.11",  # интерпретатор IDAPython
     "ida_version": "9.3",
     "packages": {"cdifflib": "1.0.6", ...}}     # null = пакет не установлен
"""
import json
import os
import sys

import idc

# Имена пакетов в pip-нотации; ключи для импорта отличаются
# (pip-имя -> модуль) там, где они расходятся.
PACKAGES = [
    ("cdifflib", "cdifflib"),
    ("scikit-learn", "sklearn"),
    ("joblib", "joblib"),
    ("pandas", "pandas"),
    ("numpy", "numpy"),
]


def _argv_param(prefix):
    for arg in idc.ARGV:
        if arg.startswith(prefix + "="):
            return arg.split("=", 1)[1].strip()
    return None


def _module_version(name):
    try:
        import importlib.metadata
        return importlib.metadata.version(name)
    except Exception:
        return "unknown"


def _python_home():
    # sys.executable внутри IDAPython - сам idat.exe (хост-процесс), а не python.exe;
    # настоящий интерпретатор - base/exec_prefix (каталог установки Python).
    return sys.exec_prefix or sys.base_prefix or sys.prefix


def check_packages():
    packages = {}
    for pip_name, module_name in PACKAGES:
        try:
            __import__(module_name)
            packages[pip_name] = _module_version(pip_name)
        except Exception:
            packages[pip_name] = None

    py_home = _python_home()
    python_exe = os.path.join(py_home, "python.exe")
    result = {
        "ok": all(v is not None for v in packages.values()),
        # Полный путь к python.exe для pip-установки из приложения; сам каталог
        # установки Python - в python_home.
        "python": python_exe if os.path.exists(python_exe) else py_home,
        "python_home": py_home,
        "python_version": "%d.%d.%d" % sys.version_info[:3],
        "packages": packages,
    }
    try:
        import idaapi
        result["ida_version"] = idaapi.get_kernel_version()
    except Exception:
        result["ida_version"] = None
    return result


def main():
    out_path = _argv_param("out")
    if not out_path:
        return 1  # некому писать результат - нечего проверять

    try:
        data = check_packages()
    except Exception as e:  # скрипт не должен ронять IDA
        data = {"ok": False, "error": str(e)}

    with open(out_path, "w", encoding="utf-8") as f:
        json.dump(data, f, ensure_ascii=False, indent=2)
    return 0 if data.get("ok") else 1


if __name__ == "__main__":
    rc = main()
    idc.qexit(rc)
