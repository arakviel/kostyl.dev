; calc(a, b, c) = b - a: xchg міняє значення місцями
section .text
global calc

calc:
    mov rax, rdi            ; rax = a
    xchg rax, rsi           ; rax = b, rsi = a
    sub rax, rsi            ; rax = b - a
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
