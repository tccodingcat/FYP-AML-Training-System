"""Archive a verified milestone without modifying its project or player."""
import hashlib
import sys
from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED

project = Path(__file__).resolve().parents[1]
milestone = sys.argv[1]
if milestone not in {"M3.2", "M4", "M5", "M6"}:
    raise SystemExit("Expected M3.2, M4, M5 or M6")
release = project / "Builds" / milestone
report = (release / "build-result.txt").read_text(encoding="utf-8")
if not report.startswith("Succeeded; errors=0"):
    raise SystemExit(report)
exe, = (file for file in (release / "Windows").glob("*.exe")
        if (release / "Windows" / (file.stem + "_Data")).is_dir())
archive = release / f"{milestone}-Unity-source.zip"
with ZipFile(archive, "x", ZIP_DEFLATED) as output:
    for directory in ("Assets", "Packages", "ProjectSettings", "Tests"):
        for file in sorted((project / directory).rglob("*")):
            relative = file.relative_to(project)
            if file.is_file() and not {"bin", "obj", "__pycache__"}.intersection(relative.parts):
                output.write(file, relative.as_posix())
with ZipFile(archive) as check:
    if check.testzip() is not None:
        raise SystemExit("Unreadable source archive")
def digest(file):
    return hashlib.sha256(file.read_bytes()).hexdigest()
hashes = [f"{digest(exe)}  Windows/{exe.name}", f"{digest(archive)}  {archive.name}"]
if milestone == "M6":
    player = release / "Northline-M6-Windows.zip"
    windows = release / "Windows"
    files = [path for path in sorted(windows.rglob("*")) if path.is_file()
             and not any(part.endswith("_DoNotShip") for part in path.relative_to(windows).parts)]
    with ZipFile(player, "x", ZIP_DEFLATED) as output:
        for path in files:
            output.write(path, path.relative_to(windows).as_posix())
    with ZipFile(player) as check:
        for path in files:
            name = path.relative_to(windows).as_posix()
            if hashlib.sha256(check.read(name)).hexdigest() != digest(path):
                raise SystemExit(f"Player archive mismatch: {name}")
    hashes.append(f"{digest(player)}  {player.name}")
(release / "SHA256.txt").write_text("\n".join(hashes) + "\n", encoding="utf-8")
print(archive, archive.stat().st_size)
