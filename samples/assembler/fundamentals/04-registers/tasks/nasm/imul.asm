; calc(a, b, c) = a*a + 10*b - c
section .text
global calc

calc:
    mov rax, rdi            ; rax = a
    imul rax, rax           ; rax = a*a
    imul rsi, rsi, 10       ; rsi = 10*b
    add rax, rsi
    sub rax, rdx
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
