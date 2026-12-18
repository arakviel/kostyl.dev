#!/usr/bin/env bash
# Запускає driver.asm у QEMU і через монітор читає текстовий буфер VGA: ./driver.sh
cd "$(dirname "$0")" || exit 1
nasm -f bin driver.asm -o driver.bin || exit 1
rm -f serial.txt screen.ppm
{ sleep 3; echo "xp /40bc 0xb8000"; echo "screendump screen.ppm"; sleep 1; echo quit; } |
  qemu-system-i386 -display none -serial file:serial.txt -monitor stdio \
    -drive format=raw,file=driver.bin | grep -a -E '^[0-9a-f]{16}:'
echo "--- послідовний порт:"
cat serial.txt
