; calc(a, b, c) = 4*a - b*b + c
section .text
global calc

calc:
    lea rax, [rdi*4]        ; rax = 4*a
    imul rsi, rsi           ; rsi = b*b
    sub rax, rsi
    add rax, rdx
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
