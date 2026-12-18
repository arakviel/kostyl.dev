; calc(a, b, c) = (a + b) * (a - c), проміжні значення в локальних змінних
section .text
global calc

calc:
    push rbp                    ; пролог: зберегти старе RBP
    mov rbp, rsp                ; RBP — опорна точка кадру
    sub rsp, 16                 ; місце для двох локальних змінних

    mov rax, rdi
    add rax, rsi
    mov [rbp - 8], rax          ; sum = a + b
    mov rax, rdi
    sub rax, rdx
    mov [rbp - 16], rax         ; diff = a - c

    mov rax, [rbp - 8]
    imul rax, [rbp - 16]        ; rax = sum * diff

    mov rsp, rbp                ; епілог: звільнити локальні
    pop rbp                     ; повернути старе RBP
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
