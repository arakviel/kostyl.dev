#!/usr/bin/env python3
"""Друкує текст із .cast без керівних послідовностей, щоб звірити лекцію з реальним виводом."""
import json
import re
import sys

for path in sys.argv[1:]:
    events = [json.loads(l) for l in open(path, encoding="utf-8").read().splitlines()[1:] if l.strip()]
    text = "".join(e[2] for e in events if e[1] == "o")
    text = re.sub(r"\x1b\][^\x07]*\x07|\x1b\[[0-9;?]*[A-Za-z]|\x1b[=>]|\x1b[()][A-Za-z0-9]|\r", "", text)
    print(f"===== {path}")
    print(text)
