# 06. Арифметичні та логічні операції: додавання, віднімання, побітові операції

Приклади до лекції `content/08.fundamentals/01.assembler/06.bit-operations.md`. Більшість файлів
`.asm` містить функцію `calc(a, b, c)`, яку викликає `main.cpp`; щоб запустити приклад, асемблюйте
потрібний файл замість `calc.asm`. Якщо поруч лежить `<ім'я>.cpp`, приклад запускають з ним.

| Файл (`masm/`, `nasm/`) | Що показує |
|---|---|
| `flags.asm`, `flags8.asm` | `CF` та `OF` після додавання й віднімання |
| `mulrep.asm`, `months.asm` | цикл з лічильником і цикл з умовою |
| `wide.asm`, `long-add.asm` | `adc`, `sbb`, `shl` разом із `rcl` |
| `logic.asm`, `zero.asm` | `and`, `or`, `xor`, `not`; способи обнулити регістр |
| `shifts.asm`, `shl-count.asm`, `pow2.asm`, `mul-shift.asm` | зсуви й обертання |
| `checksum.asm` | обхід байтів числа обертанням |
| `perms.asm`, `has.asm`, `toggle.asm`, `bt.asm` | бітові маски |
| `rgb-pack.asm`, `rgb-unpack.asm` | кілька значень в одному числі |
| `hamming.asm`, `kernighan.asm`, `popcnt.asm` | підрахунок бітів |
| `predict.asm` | практичне завдання «передбачте регістри» |

`errors/` — помилки асемблера та помилки в обчисленнях, `tasks/` — розв'язки міні-завдань,
`practice/` — розв'язки практичних завдань, `arm64/` — прапорці та бітові операції на ARM64,
`bits.cs` — ті самі операції мовою C# (`dotnet run bits.cs`).
Перевірка на Windows і Linux: `tools/asm-check/run.sh 06-bit-operations`.
