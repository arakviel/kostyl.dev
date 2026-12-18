; calc(a) = a, у молодшому байті якого записано 0
section .text
global calc

calc:
    mov rax, rdi            ; rax = a
    mov al, 0               ; обнулити лише молодший байт
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
