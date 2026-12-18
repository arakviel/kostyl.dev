# 08. Робота з перериваннями: обробка, вектори переривань

Приклади до лекції `content/08.fundamentals/01.assembler/08.interrupts.md`.

## Програми під Windows і Linux (`masm/`, `nasm/`)

Кожен файл `.asm` містить функцію `calc`. Оболонка - `main.cpp` (три числа), а якщо поруч із ним є
`<ім'я>.cpp`, то `<ім'я>.asm` збирається з ним.

| Файл | Що показує |
|---|---|
| `hello.asm` | `syscall` (Linux) і `WriteFile` (Windows) |
| `write-error.asm` | помилка системного виклику та `GetLastError` |
| `nasm/int80.asm` | старий інтерфейс `int 0x80` у 64-бітній програмі |
| `faults.asm` + `faults.cpp` | винятки процесора, SEH і сигнали |
| `resume.asm` + `resume.cpp` | виправлення причини винятку, fault і trap |

`errors/` - програми, що завершуються аварійно, `tasks/` - розв'язки міні-завдань,
`practice/` - розв'язки практичних завдань, `arm64/` - системний виклик на ARM64.
Перевірка на Windows і Linux: `tools/asm-check/run.sh 08-interrupts`.

## Реальний режим (`boot/`)

Завантажувальні сектори для QEMU. Потрібні `nasm` і `qemu-system-i386`
(`apt install nasm qemu-system-x86`).

```bash
cd boot
./run.sh ivt            # також handler, timer, task-vector, practice-int3
```

`iret.asm` призначений для покрокового перегляду в GDB (команди - в лекції), `lib.inc` - спільні
підпрограми друку.

## AVR (`avr/`)

ATmega328P, асемблер `avra`, симулятор `simavr`, дебагер `avr-gdb`
(`apt install avra simavr gdb-avr binutils-avr`).

```bash
cd avr
./run.sh int0           # також no-save, task-edges, practice-priority
```

`run.sh` перед запуском заповнює пропуски в HEX-файлі (`avr-objcopy`): simavr 1.6 з HEX,
у якому є пропуски між вектором і кодом, завантажує програму не повністю.
