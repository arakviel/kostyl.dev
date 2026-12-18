; calc(a, b, c) = a*b - c
section .text
global calc

calc:
    mov rax, rdi            ; rax = a
    imul rax, rsi           ; rax = a*b
    sub rax, rdx            ; rax = a*b - c
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
