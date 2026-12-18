; calc(a, b, c) = 5*a + 4*b - 1 без add, sub та imul
section .text
global calc

calc:
    lea rax, [rdi + rdi*4]  ; rax = 5*a
    lea rax, [rax + rsi*4 - 1]
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
