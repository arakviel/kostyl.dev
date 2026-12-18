; calc(a, b, c) = (a + b + c) / 3
section .text
global calc

calc:
    mov rax, rdi
    add rax, rsi
    add rax, rdx            ; rax = a + b + c
    cqo                     ; rdx:rax = сума зі знаком
    mov r9, 3
    idiv r9
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
