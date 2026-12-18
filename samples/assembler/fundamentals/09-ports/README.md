# 09. Взаємодія з апаратним забезпеченням: порти введення-виведення

Приклади до лекції `content/08.fundamentals/01.assembler/09.ports.md`.

## Порти з програми користувача

| Файл | Що показує |
|---|---|
| `privileged.cpp` + `masm/`, `nasm/privileged.asm` | `in`, `out`, `cli` у кільці 3: виняток `C0000096` у Windows, `SIGSEGV` у Linux |
| `errors/*/in-port.asm` | та сама помилка без обробника |
| `trace.list` | значення `CS` та прапорців у дебагері |

Перевірка на Windows і Linux: `tools/asm-check/run.sh 09-ports`. Ця перевірка не запускає `boot/` і `avr/`.

## `boot/`: завантажувальні сектори (NASM + QEMU)

| Файл | Що показує |
|---|---|
| `serial.asm` | COM1 з опитуванням регістра стану |
| `rtc.asm` | годинник: порт адреси `0x70`, порт даних `0x71` |
| `keyboard.asm` | опитування клавіатури, скан-коди |
| `vga.asm` | текстовий буфер VGA `0xB8000` (MMIO) |
| `tasks/` | `exit-code.asm`, `until-esc.asm`, `date.asm` |

```bash
nasm -f bin serial.asm -o serial.bin
qemu-system-i386 -drive format=raw,file=serial.bin -display none -serial stdio \
  -device isa-debug-exit,iobase=0xf4,iosize=4
```

`rtc.asm` та `tasks/date.asm` запускайте з `-rtc base=2026-12-18T09:41:00`. Для клавіатури:
`-serial file:kbd.txt -monitor stdio`, далі `sendkey a` тощо. Для `vga.asm`: `-monitor stdio`,
`screendump vga.ppm`, `x /4hx 0xb8000`, `info mtree`, `i /b 0x3fd`.

## `avr/`: ATmega328P (avra + simavr)

| Файл | Що показує |
|---|---|
| `led.asm` | `sbi DDRB`, `sbi PORTB` |
| `pins.asm` | `DDRB`, `PORTB`, `PINB` крок за кроком |
| `blink.asm` | програмна затримка |
| `button.asm` | кнопка з внутрішньою підтяжкою |
| `toggle-naive.asm`, `toggle.asm` | брязкіт контактів та його усунення |
| `seg7.asm` | семисегментний індикатор, таблиця у Flash |
| `portlog.c`, `press.txt` | запуск HEX у `libsimavr` з журналом портів і сигналом кнопки |
| `wokwi/*.diagram.json` | схеми для Wokwi |
| `tasks/` | розв'язки завдань лекції |

```bash
avra -I /usr/share/avra blink.asm
gcc portlog.c -o portlog -I/usr/include/simavr -lsimavr
./portlog blink.hex 2100
./portlog toggle.hex 450 press.txt
```

Потрібні пакети Ubuntu: `avra simavr gdb-avr libsimavr-dev gcc qemu-system-x86 nasm`.
