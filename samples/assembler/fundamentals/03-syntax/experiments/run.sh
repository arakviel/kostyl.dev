#!/usr/bin/env bash
# Досліди лекції 3 на Linux x86-64: розміри файлів, програма без C++, імена в об'єктному файлі.
cd "$(dirname "$0")/.." && out=$(mktemp -d) && src=$PWD && cd "$out" || exit 1
for n in big-data big-bss; do
  nasm -f elf64 "$src/experiments/nasm/$n.asm" -o "$n.o" && g++ "$src/main.cpp" "$n.o" -o "$n" &&
    echo "$n: об'єктний файл $(stat -c %s "$n.o") Б, програма $(stat -c %s "$n") Б"
done
nasm -f elf64 "$src/experiments/nasm/start.asm" -o start.o && ld start.o -o start && ./start; echo "start: код завершення $?"
nasm -f elf64 "$src/nasm/procs.asm" -o procs.o && nm procs.o
