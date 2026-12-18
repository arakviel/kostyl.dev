; calc(a, b, c) = c - a - b
section .text
global calc

calc:
    mov rax, rdx        ; rax = c
    sub rax, rdi        ; rax = c - a
    sub rax, rsi        ; rax = c - a - b
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
