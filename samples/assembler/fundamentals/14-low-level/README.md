# 14. Низькорівневе програмування: приклади (драйвери, вбудовані системи)

Приклади до лекції `content/08.fundamentals/01.assembler/14.low-level.md`.

## Програми під Windows і Linux (`masm/`, `nasm/`)

| Файл | Що показує |
|---|---|
| `coro.cpp` + `masm/`, `nasm/coro.asm` | перемикання контексту: дві співпрограми з власними стеками |
| `ctxtrace.asm` (оболонка `main.cpp`) | те саме в мініатюрі: функція `calc` переходить на другий стек і повертається |
| `crypto.cpp` + `crypto.asm` | чверть-раунд ChaCha20 (вектор RFC 8439), порівняння буферів із раннім виходом і без нього |
| `sad.cpp` + `sad.asm` | сума модулів різниць 16 байтів інструкцією `psadbw` |
| `aslr.cpp` + `aslr.asm` | адреси та права доступу стека, купи й коду; запускається тричі |
| `trace.list` | кроки `ctxtrace` у дебагері (регістри та стек) |
| `errors/*/no-save.asm` | перемикання контексту без збереження `rbx` |
| `tasks/*/rotl32.asm` | розв'язок практичного завдання з `rol` |

Перевірка на Windows і Linux: `tools/asm-check/run.sh 14-low-level`. Ця перевірка не запускає `boot/`, `uefi/`, `avr/`, `aarch64/`, `protect/`, `reverse/`.

## `boot/`: завантаження (NASM + QEMU)

| Файл | Що показує |
|---|---|
| `stage1.asm`, `stage2.asm`, `lib.inc`, `build.sh` | двоетапний завантажувач: MBR читає другий етап через `int 0x13`, той друкує карту пам'яті (`int 0x15`, `0xE820`) і переходить у захищений режим |
| `driver.asm`, `driver.sh` | ядро-модель з таблицею драйверів: послідовний порт (порти) і VGA (пам'ять) |

```bash
cd boot && ./build.sh && ./driver.sh
```

Потрібні `nasm` і `qemu-system-x86` (`apt install nasm qemu-system-x86`).

## `uefi/`: програма UEFI

`hello.asm` збирає файл PE32+ вручну (`nasm -f bin`), `run.sh` запускає його в QEMU з OVMF
(`apt install nasm qemu-system-x86 ovmf`).

## `avr/`: прошивка ATmega328P

| Файл | Що показує |
|---|---|
| `firmware.asm` | таблиця векторів, startup-код (копіювання `.data`, обнулення `.bss`), головний цикл зі сном, обробник, сторожовий таймер |
| `startup.c` | те саме мовою C: що додає `avr-gcc` перед `main` |
| `run.sh` | збірка й запуск у `simavr` |
| `tasks/` | розв'язок завдання |

Потрібні `avra`, `simavr`, `libsimavr-dev`, `gcc`, `gcc-avr`, `binutils-avr` (`apt install ...`).
Журнал портів дає `avrlab.c` з `../../11-avr/avr/`.

## `protect/`, `reverse/`: захист стека та вправи з дизасемблером

`protect/canary.cpp` збирається з `-fstack-protector-strong` і без нього; `reverse/*.cpp` —
функції, які дизасемблює `objdump -d -M intel`.

## `aarch64/`: перемикання контексту на ARM64

`switch_context.s` і `coro.cpp` — ті самі співпрограми для процесора ARM64 (перевірено на Linux aarch64):

```bash
g++ coro.cpp switch_context.s -o coro && ./coro
```
