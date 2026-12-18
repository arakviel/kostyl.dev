; calc(a, b, c) = (a + b) * (b + c) * (c + a), три локальні змінні
section .text
global calc

calc:
    push rbp
    mov rbp, rsp
    sub rsp, 32                 ; три змінні по 8 байтів, кратно 16

    mov rax, rdi
    add rax, rsi
    mov [rbp - 8], rax          ; ab = a + b
    mov rax, rsi
    add rax, rdx
    mov [rbp - 16], rax         ; bc = b + c
    mov rax, rdx
    add rax, rdi
    mov [rbp - 24], rax         ; ca = c + a

    mov rax, [rbp - 8]
    imul rax, [rbp - 16]
    imul rax, [rbp - 24]

    mov rsp, rbp
    pop rbp
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
