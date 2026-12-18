; calc(a) = кількість нульових бітів у a
section .text
global calc

calc:
    popcnt r9, rdi          ; одиниць
    mov rax, 64
    sub rax, r9             ; нулів = 64 - одиниць
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
