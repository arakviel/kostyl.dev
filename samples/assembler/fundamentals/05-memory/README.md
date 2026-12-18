# 05. Управління пам'яттю: сегменти, адресація, стек

Приклади до лекції `content/08.fundamentals/01.assembler/05.memory.md`. Кожен файл `.asm`
містить функцію `calc`. Оболонка — `main.cpp` (три числа), а якщо поруч із ним є `<ім'я>.cpp`,
то `<ім'я>.asm` збирається з ним.

| Файл (`masm/`, `nasm/`) | Що показує |
|---|---|
| `modes.asm` | режими адресації |
| `where.asm` + `where.cpp` | адреси коду, даних, купи та стека |
| `array.asm` + `array.cpp` | масив `int` із C++ |
| `matrix.asm`, `string.asm` + `string.cpp` | двовимірна таблиця, байти рядка |
| `struct.asm` + `struct.cpp`, `offsets.asm` | поля структури та вирівнювання |
| `stack.asm`, `calls.asm`, `frame.asm` | `push` і `pop`, `call` і `ret`, кадр стека |
| `align.asm`, `unaligned.asm` | вирівнювання стека на 16 байтів |
| `delivery.asm`, `trip.asm`, `ticket.asm`, `hours.asm` | `if`, `if`/`else`, ланцюжок і складена умова |
| `signed.asm`, `element.asm` | знакові й беззнакові переходи, перевірка межі масиву |

`errors/` — помилки build і помилки під час запуску, `tasks/` — розв'язки міні-завдань,
`practice/` — розв'язки практичних завдань, `arm64/` — стек і адресація на ARM64.
Перевірка на Windows і Linux: `tools/asm-check/run.sh 05-memory`.
