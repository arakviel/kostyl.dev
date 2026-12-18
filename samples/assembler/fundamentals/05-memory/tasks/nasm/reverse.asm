; calc(a, b, c) = 100*c + 10*b + a: a і c міняються місцями через стек
section .text
global calc

calc:
    push rdi
    push rdx
    pop rdi                 ; rdi = c
    pop rdx                 ; rdx = a
    imul rax, rdi, 100
    imul rsi, rsi, 10
    add rax, rsi
    add rax, rdx
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
