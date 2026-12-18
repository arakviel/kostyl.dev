# 13. Інтеграція з високорівневими мовами: виклик функцій C з Асемблера

Приклади до лекції `content/08.fundamentals/01.assembler/13.c-interop.md`. Кожен файл `.asm`
містить функцію `calc`, якщо в таблиці не сказано інакше. Оболонка — `main.cpp` (три числа),
а якщо поруч із ним є `<ім'я>.cpp`, то `<ім'я>.asm` збирається з ним.

| Файл (`masm/`, `nasm/`) | Що показує |
|---|---|
| `calc.asm` | базова функція для `errors/no-extern.cpp` |
| `digits.asm` + `digits.cpp` | вісім параметрів: регістри й стек |
| `widths.asm` + `widths.cpp` | параметр `int` і старші біти регістра |
| `mixed.asm` + `mixed.cpp` | цілі й `double` упереміш |
| `volatile.asm`, `report.asm` + `report.cpp` | летючі та збережувані регістри |
| `leaf.asm` | тимчасові значення без `sub rsp` |
| `shadow.asm` + `shadow.cpp` (MASM), `redzone.asm` + `redzone.cpp` (NASM) | тіньовий простір і червона зона |
| `print.asm`, `average.asm`, `average-bad.asm`, `no-lib.asm` | `printf` |
| `read.asm` + `read.cpp` | `scanf` |
| `sort.asm` + `sort.cpp` | `qsort` із компаратором на асемблері |
| `order.asm`, `flush.asm` | порядок виведення `printf` і прямого запису |
| `info.asm` + `info.cpp` | `GetSystemInfo` і `sysconf` |
| `byval.asm`, `divmod.asm` | структури за значенням і як результат |
| `intrin.asm` + `intrin.cpp` | інтринсики та їхні асемблерні двійники |
| `unwind.asm` (MASM), `noframe.asm` (NASM) + `unwind.cpp`, `noframe.cpp` | виняток крізь асемблерний кадр |

`errors/` — помилки build, `tasks/` — розв'язки міні-завдань, `practice/` — розв'язки практичних
завдань, `arm64/` — виклик `printf` на ARM64, `compiler/` — файл для `g++ -O2 -S`,
`csharp/` — виклик асемблерної функції з C# (перевірено на macOS x86-64 через Rosetta).
Перевірка на Windows і Linux: `tools/asm-check/run.sh 13-c-interop`.
