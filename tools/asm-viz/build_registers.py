#!/usr/bin/env python3
"""traces-registers.txt -> public/asm-viz/registers-parts.json (лекція 4)."""
import json
import subprocess
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
SAMPLES = ROOT / "samples/assembler/fundamentals/04-registers"
NAMES = {"masm": "MASM (Windows)", "nasm": "NASM (Linux)"}


def traces():
    data = {}
    for line in (ROOT / "tools/asm-viz/traces-registers.txt").read_text(encoding="utf-8").splitlines():
        if not line.startswith("#"):
            track, _, value = line.split("|")
            data.setdefault(track, []).append(value)
    return data


def scene(track, states):
    code = (SAMPLES / track / "calc.asm").read_text(encoding="utf-8").rstrip().splitlines()
    lines = [i for i, t in enumerate(code) if t.strip().startswith(("mov ", "ret"))]
    notes = [
        "calc щойно викликана. У RAX — залишок попереднього коду. Підсвічена інструкція виконається наступною.",
        "mov rax, -1 заповнила всі 64 біти одиницями.",
        "Запис в AL змінив лише молодший байт: FF стало 11. Решта 56 бітів не змінилася.",
        "Запис в AX змінив два молодші байти. Старші 48 бітів досі заповнені одиницями.",
        "Запис в EAX поклав 33333333 у молодші 32 біти та обнулив старші 32. Це значення й поверне функція.",
    ]
    steps = []
    for i, (value, note) in enumerate(zip(states, notes)):
        changed = ["rax"] if i and value != states[i - 1] else []
        steps.append({"line": lines[i], "note": note, "regs": {"rax": value}, "changed": changed})
    return {"id": track, "name": NAMES[track], "code": code, "roles": {"rax": "результат"}, "steps": steps}


def main():
    data = traces()
    scenes = [scene(t, data[t]) for t in NAMES]
    codes = ["\n".join(s["code"]) for s in scenes]
    colored = subprocess.run(["node", str(ROOT / "tools/asm-viz/highlight.mjs")], input=json.dumps(codes),
                             capture_output=True, text=True, check=True).stdout
    for s, tokens in zip(scenes, json.loads(colored)):
        s["tokens"] = tokens
    doc = {"title": "Запис у частини регістра RAX", "pace": 2200, "scenes": scenes}
    out = ROOT / "public/asm-viz/registers-parts.json"
    out.write_text(json.dumps(doc, ensure_ascii=False, indent=1), encoding="utf-8")
    print(out)


if __name__ == "__main__":
    main()
