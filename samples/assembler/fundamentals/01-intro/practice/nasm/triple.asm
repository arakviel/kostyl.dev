; calc(a, b, c) = 3*a - b, параметр c не використовується
section .text
global calc

calc:
    mov rax, rdi        ; rax = a
    add rax, rdi        ; rax = 2a
    add rax, rdi        ; rax = 3a
    sub rax, rsi        ; rax = 3a - b
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
