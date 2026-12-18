; помилка асемблера: такого масштабу немає
section .text
global calc

calc:
    lea rax, [rdi + rsi*7]
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
