"""
Скрипт проверки пакетов Python, нужных ML-эвристикам Diaphora
(scripts/diaphora/requirements.txt: cdifflib, scikit-learn, joblib, pandas, numpy).

Запускается двумя способами:
  1) в интерпретаторе дифф-фазы Diaphora (pythonw/python.exe):
       pythonw.exe check_ida_packages.py out=<путь>
  2) внутри IDAPython (экспорт/плагин):
       idat.exe -A -t -Scheck_ida_packages.py "out=<путь>" -L<лог>

Результат пишется в JSON-файл (stdout idat при перенаправлении пуст), затем
idc.qexit() либо sys.exit(). Схема:
    {"ok": true/false, "error": "...",           # только при ok=false
     "python": "...", "python_version": "3.11",  # интерпретатор для pip
     "ida_version": "9.3",                       # только при запуске из IDA
     "packages": {"cdifflib": "1.0.6", ...}}     # null = пакет не установлен
"""
import json
import os
import sys

try:
    import idc
except Exception:  # запуск обычным Python (дифф-фаза Diaphora)
    idc = None

# Имена пакетов в pip-нотации; ключи для импорта отличаются
# (pip-имя -> модуль) там, где они расходятся.
PACKAGES = [
    ("cdifflib", "cdifflib"),
    ("scikit-learn", "sklearn"),
    ("joblib", "joblib"),
    ("pandas", "pandas"),
    ("numpy", "numpy"),
]


def _args():
    return idc.ARGV if idc is not None else sys.argv[1:]


def _argv_param(prefix):
    for arg in _args():
        if arg.startswith(prefix + "="):
            return arg.split("=", 1)[1].strip()
    return None


def _module_version(name):
    try:
        import importlib.metadata
        return importlib.metadata.version(name)
    except Exception:
        return "unknown"


def _python_home_and_exe():
    # Внутри IDAPython sys.executable - сам idat.exe (хост-процесс), а не
    # python.exe; настоящий интерпретатор - base/exec_prefix. При запуске
    # обычным Python (в т.ч. pythonw) настоящий интерпретатор - sys.executable.
    if idc is not None:
        home = sys.exec_prefix or sys.base_prefix or sys.prefix
        exe = os.path.join(home, "python.exe")
        return home, exe if os.path.exists(exe) else home
    exe = sys.executable
    if os.path.basename(exe).lower().startswith("pythonw"):
        cand = os.path.join(os.path.dirname(exe), "python.exe")
        if os.path.exists(cand):
            exe = cand
    return os.path.dirname(exe), exe


def check_packages():
    packages = {}
    for pip_name, module_name in PACKAGES:
        try:
            __import__(module_name)
            packages[pip_name] = _module_version(pip_name)
        except Exception:
            packages[pip_name] = None

    py_home, python_exe = _python_home_and_exe()
    result = {
        "ok": all(v is not None for v in packages.values()),
        # Полный путь к python.exe для pip-установки из приложения; сам каталог
        # установки Python - в python_home.
        "python": python_exe,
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
    except Exception as e:  # скрипт не должен ронять хост
        data = {"ok": False, "error": str(e)}

    with open(out_path, "w", encoding="utf-8") as f:
        json.dump(data, f, ensure_ascii=False, indent=2)
    return 0 if data.get("ok") else 1


if __name__ == "__main__":
    rc = main()
    if idc is not None:
        idc.qexit(rc)
    else:
        sys.exit(rc)
