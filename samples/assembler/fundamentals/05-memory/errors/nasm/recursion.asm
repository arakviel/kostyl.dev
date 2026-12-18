; помилка під час запуску: процедура викликає себе без кінця
section .text
global calc

calc:
    call calc
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
