; calc(a, b, c) = (a + b) * (a - c), проміжні значення в червоній зоні
section .text
global calc

calc:
    mov rax, rdi
    add rax, rsi
    mov [rsp-8], rax            ; sum: нижче RSP, без sub
    mov rax, rdi
    sub rax, rdx
    mov [rsp-16], rax           ; diff
    mov rax, [rsp-8]
    imul rax, [rsp-16]
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
