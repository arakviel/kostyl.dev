#!/usr/bin/env bash
# Асемблює приклади лекції 14 для AVR і виконує їх у simavr.
# Ubuntu (WSL2, Docker): apt install -y avra simavr libsimavr-dev gcc gcc-avr binutils-avr gdb-avr
cd "$(dirname "$0")" || exit 1
work=$(mktemp -d)
avra -I /usr/share/avra -l "$work/firmware.lst" -o "$work/firmware.hex" firmware.asm > "$work/firmware.log" 2>&1 || { cat "$work/firmware.log"; exit 1; }
avra -D FREEZE -I /usr/share/avra -o "$work/freeze.hex" firmware.asm > "$work/freeze.log" 2>&1 || { cat "$work/freeze.log"; exit 1; }
sed 's/\.db 3, (1 << LED_BLINK)/.db 2, (1 << PB4)/' firmware.asm > "$work/period.asm"
avra -I /usr/share/avra -o "$work/period.hex" "$work/period.asm" > "$work/period.log" 2>&1 || { cat "$work/period.log"; exit 1; }
rm -f ./*.cof ./*.eep.hex ./*.obj ./*.hex
gcc ../../11-avr/avr/avrlab.c -o "$work/avrlab" -I/usr/include/simavr -lsimavr || exit 1

echo "== firmware: порт B і SRAM 0x100..0x105 (period, led_mask, ticks, tick_flag, blinks, reset_cause)"
"$work/avrlab" "$work/firmware.hex" 1300 -p B -m 0x100:6
echo "== freeze: після четвертого перемикання головний цикл зависає"
"$work/avrlab" "$work/freeze.hex" 2300 -p B -m 0x100:6
echo "== tasks/period: period = 2, перемикається PB4"
"$work/avrlab" "$work/period.hex" 900 -p B -m 0x100:6
echo "== HEX-файл firmware"
cat "$work/firmware.hex"
echo "== startup.c: розміри та дизасемблер"
avr-gcc -mmcu=atmega328p -Os -o "$work/startup.elf" startup.c && avr-size "$work/startup.elf"
avr-objdump -d "$work/startup.elf" | sed -n '/<__ctors_end>:/,/<__bad_interrupt>:/p'
cp "$work/period.asm" tasks/period.asm
rm -rf "$work"
