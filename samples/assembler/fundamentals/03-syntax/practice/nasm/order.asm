; calc(a, b, c) = a + b + c + DELIVERY - DISCOUNT
DELIVERY    equ 70
DISCOUNT    equ 15

section .text
global calc

calc:
    mov rax, rdi
    add rax, rsi
    add rax, rdx
    add rax, DELIVERY
    sub rax, DISCOUNT
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
