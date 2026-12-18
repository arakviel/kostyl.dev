# 04. Робота з регістрами: завантаження, збереження, арифметичні операції

Приклади до лекції `content/08.fundamentals/01.assembler/04.registers.md`. Кожен файл `.asm`
містить функцію `calc(a, b, c)`, яку викликає `main.cpp`; щоб запустити приклад, асемблюйте
потрібний файл замість `calc.asm`.

| Файл (`masm/`, `nasm/`) | Що показує |
|---|---|
| `calc.asm` | запис у `AL`, `AX`, `EAX` |
| `swap.asm` | `xchg` |
| `load.asm` | `mov` і `lea` зі змінною |
| `lea.asm` | арифметика інструкцією `lea` |
| `zero-extend.asm`, `sign-extend.asm` | `movzx`, `movsx` |
| `product.asm`, `mul-high.asm` | `imul`, `mul` |
| `quotient.asm`, `remainder.asm` | `cqo`, `idiv`, перевірка дільника |
| `expression.asm` | `(a*b + c) / (a - b)` |

`errors/` — помилки асемблера та помилки під час виконання, `tasks/` — розв'язки міні-завдань,
`practice/` — розв'язки практичних завдань, `arm64/` — ділення на ARM64.
Перевірка на Windows і Linux: `tools/asm-check/run.sh 04-registers`.
