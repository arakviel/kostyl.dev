; calc(a, b, c) = 2*(a + b) - c
section .text
global calc

calc:
    mov rax, rdi        ; rax = a
    add rax, rsi        ; rax = a + b
    add rax, rax        ; rax = 2(a + b)
    sub rax, rdx        ; rax = 2(a + b) - c
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
