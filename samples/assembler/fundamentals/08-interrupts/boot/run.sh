#!/usr/bin/env bash
# Асемблює завантажувальний сектор і запускає його в QEMU: ./run.sh ivt
# Потрібні nasm і qemu-system-i386 (Ubuntu: apt install nasm qemu-system-x86).
cd "$(dirname "$0")" || exit 1
name=${1:?який приклад запустити: ivt, handler, timer}
nasm -f bin "$name.asm" -o "$name.bin" || exit 1
qemu-system-i386 -display none -serial stdio \
  -device isa-debug-exit,iobase=0xf4,iosize=4 \
  -drive format=raw,file="$name.bin"
true                                # QEMU повертає код 1 після вимкнення через порт
