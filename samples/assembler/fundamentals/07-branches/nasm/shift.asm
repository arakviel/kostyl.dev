; calc(items, count): зсуває count елементів на одну позицію праворуч
section .text
global calc

calc:
    mov rcx, rsi
    lea rsi, [rdi + rcx*8 - 8]      ; останній елемент джерела
    lea rdi, [rdi + rcx*8]          ; на 8 байтів далі
    std                             ; DF = 1: адреси спадають
    rep movsq
    cld                             ; повернути DF = 0 до виходу з функції
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
