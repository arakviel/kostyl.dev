#!/usr/bin/env bash
# Асемблює програму AVR, запускає її в simavr і читає регістри через avr-gdb.
# ./run.sh int0      Потрібні avra, simavr, gdb-avr і binutils-avr (Ubuntu: apt install ...).
cd "$(dirname "$0")" || exit 1
name=${1:?який приклад запустити: int0, no-save, task-edges, practice-priority}
avra -I /usr/share/avra -l "$name.lst" "$name.asm" > avra.log 2>&1 || { cat avra.log; exit 1; }

# адреса мітки done: avra рахує слова, GDB - байти
address=$(awk '/rjmp done +; кінець/ { sub("^C:", "", $1); print $1 }' "$name.lst")

# simavr 1.6 з HEX-файлу з пропусками завантажує не все, тому пропуски заповнюються
avr-objcopy -I ihex -O binary --gap-fill 0xff "$name.hex" "$name.bin" || exit 1
avr-objcopy -I binary -O ihex "$name.bin" "$name-flat.hex" || exit 1

simavr -g -m atmega328p -f 16000000 "$name-flat.hex" > /dev/null 2>&1 &
simulator=$!
sleep 1
timeout 30 avr-gdb -q -batch \
  -ex 'target remote :1234' \
  -ex "break *$((16#$address * 2))" \
  -ex continue \
  -ex 'printf "r17 = %d\n", $r17' \
  -ex 'printf "r19 = %d\n", $r19' \
  -ex 'printf "r20 = %02x\n", $r20' 2>&1 | grep '^r[0-9]'
kill "$simulator"
