# 07. Умовні переходи та цикли

Приклади до лекції `content/08.fundamentals/01.assembler/07.branches.md`. Кожен файл `.asm`
містить функцію `calc`. Більшість прикладів викликає `main.cpp`; якщо поруч є `<ім'я>.cpp`
(масиви, рядки), замість `main.cpp` використовується він. Щоб запустити приклад у своєму проєкті,
вставте текст файла `.asm` у `calc.asm`, а текст відповідного `.cpp` — у `main.cpp`.
Набори вхідних даних: `<ім'я>.inputs.txt` або `inputs.txt`.

| Файл (`masm/`, `nasm/`) | Що показує |
|---|---|
| `compare.asm` | прапорці після `cmp` |
| `grade.asm`, `leap-year.asm` | ланцюжок else-if, складена умова |
| `days.asm`, `calculator.asm` | switch порівняннями та таблицею переходів |
| `clamp.asm`, `triangle.asm` | `cmovcc`, `setcc` |
| `collatz.asm`, `installments.asm`, `loop.asm` | while, do-while, інструкція `loop` |
| `squares.asm`, `bottom.asm`, `find.asm`, `in-range.asm`, `sort.asm` | цикли по масиву |
| `digits.asm`, `mask.asm` | цикли по рядку |
| `fill.asm`, `copy.asm`, `search.asm`, `equal.asm` | `rep stosq`, `rep movsq`, `repne scasb`, `repe cmpsb` |
| `smear.asm`, `shift.asm` | копіювання блоків, що перекриваються |

`errors/` — помилки асемблера та лінкера, `tasks/` — розв'язки міні-завдань, `practice/` —
розв'язки практичних завдань, `arm64/` — вибір більшого з трьох на ARM64, `listing/` — лістинг переходів, `compiler/` — функції на C++ для порівняння з компілятором, `trace.list` — зняття
регістрів дебагером для покрокових схем (`tools/asm-viz/build_branches.py`).
Перевірка на Windows і Linux: `tools/asm-check/run.sh 07-branches`.
