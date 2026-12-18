#!/usr/bin/env bash
# Асемблює приклади лекції 11 і виконує їх у simavr.
# Ubuntu (WSL2, Docker): apt install -y avra simavr libsimavr-dev gcc
# ./run.sh
cd "$(dirname "$0")" || exit 1
work=$(mktemp -d)
for file in *.asm; do
    name=${file%.asm}
    avra -I /usr/share/avra -o "$work/$name.hex" "$file" > "$work/$name.log" 2>&1 || { cat "$work/$name.log"; exit 1; }
done
rm -f ./*.cof ./*.eep.hex ./*.obj ./*.hex
gcc avrlab.c -o "$work/avrlab" -I/usr/include/simavr -lsimavr || exit 1

lab() {
    local name=$1; shift
    echo "== $name $*"
    "$work/avrlab" "$work/$name.hex" "$@"
}
lab memory 2 -m 0x100:10
lab eeprom 20 -p B -n 3 -e 0:1
lab delay 3100 -p B
lab timer-poll 2100 -p B
lab timer-irq 2100 -p B
lab sleep 2100 -p B
lab pwm 20 -w D6
lab adc 5 -a 2500 -m 0x100:2
lab uart 80 -r "abc Lab-11 xyz"; echo
lab meter 1600 -a 2500 -w D6
rm -rf "$work"
