; calc(a, b, c) = a + b - c
section .text
global calc

calc:
    mov rax, rdi
    add rax, rsi
    sub rax, rdx
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
