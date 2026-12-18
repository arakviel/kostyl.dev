; calc(a, b, c) = остача від a / b; якщо b = 0, повертає 0
section .text
global calc

calc:
    mov rax, rdi            ; rax = ділене a
    mov r9, rsi             ; r9 = дільник b
    cmp r9, 0
    je .div_zero
    cqo                     ; rdx:rax = a зі знаком
    idiv r9                 ; rax = частка, rdx = остача
    mov rax, rdx            ; остача замість частки
    ret
.div_zero:
    mov rax, 0
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
