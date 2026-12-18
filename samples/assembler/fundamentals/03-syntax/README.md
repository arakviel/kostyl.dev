# Приклади до лекції «Основи синтаксису асемблера»

| Файл (`masm/`, `nasm/`) | Що показує | Вивід для `5 7 2` |
|---|---|---|
| `calc.asm` | секції коду, сталих, даних і без значень | 155 |
| `data.asm` | визначення та резервування даних, розміри | 102 |
| `macro.asm` | константи та макрос | 41 |
| `address.asm` | значення й адреса, специфікатори розміру | 42 |
| `procs.asm` | мітки, дві процедури, зовнішня змінна `bonus` | 1012 |

`main.cpp` однаковий для всіх файлів. `tasks/` і `practice/` — розв'язки завдань, `errors/` — типові помилки.

Збирання одного прикладу (замість `calc` підставте ім'я файлу):

```bash
# MASM, x64 Native Tools Command Prompt
ml64 /c /Zi masm\calc.asm
cl /EHsc /Zi main.cpp calc.obj /Fe:app.exe

# NASM, Linux
nasm -f elf64 -g -F dwarf nasm/calc.asm -o calc.o
g++ -g main.cpp calc.o -o app
```

`experiments/run.sh` повторює досліди з лекції на Linux x86-64: розміри файлів з `.data` і `.bss`, програму без C++ та таблицю імен об'єктного файлу.
