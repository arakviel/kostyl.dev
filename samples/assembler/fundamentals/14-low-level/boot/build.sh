#!/usr/bin/env bash
# Збирає disk.img із двох етапів і запускає його в QEMU: ./build.sh
# Потрібні nasm і qemu-system-i386 (Ubuntu: apt install nasm qemu-system-x86).
cd "$(dirname "$0")" || exit 1
nasm -f bin stage1.asm -o stage1.bin || exit 1
nasm -f bin stage2.asm -o stage2.bin || exit 1
cat stage1.bin stage2.bin > disk.img
ls -l stage1.bin stage2.bin disk.img
qemu-system-i386 -display none -serial stdio \
  -device isa-debug-exit,iobase=0xf4,iosize=4 \
  -drive format=raw,file=disk.img
echo "код виходу QEMU: $?"
