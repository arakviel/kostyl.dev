; calc(a, b, c) = 3*a + b + 10 двома інструкціями lea
section .text
global calc

calc:
    lea rax, [rdi + rdi*2]  ; rax = 3*a
    lea rax, [rax + rsi + 10]
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
