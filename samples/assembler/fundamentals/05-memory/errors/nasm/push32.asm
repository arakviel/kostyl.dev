; помилка асемблера: 32-бітного push у 64-бітному режимі немає
section .text
global calc

calc:
    push eax
    pop eax
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
