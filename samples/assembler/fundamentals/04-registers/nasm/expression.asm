; calc(a, b, c) = (a*b + c) / (a - b); якщо a = b, повертає 0
section .text
global calc

calc:
    mov rax, rdi            ; rax = a
    imul rax, rsi           ; rax = a*b
    add rax, rdx            ; rax = a*b + c; c у rdx більше не потрібне
    mov r9, rdi
    sub r9, rsi             ; r9 = a - b
    cmp r9, 0
    je .div_zero
    cqo                     ; rdx:rax = чисельник
    idiv r9
    ret
.div_zero:
    mov rax, 0
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
