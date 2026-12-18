; calc(a, b, c) = b - a + 1 без sub
section .text
global calc

calc:
    mov rax, rdi            ; rax = a
    neg rax                 ; rax = -a
    add rax, rsi            ; rax = b - a
    inc rax
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
