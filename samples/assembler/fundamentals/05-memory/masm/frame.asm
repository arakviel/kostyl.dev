; calc(a, b, c) = (a + b) * (a - c), проміжні значення в локальних змінних
.code

calc PROC
    push rbp                    ; пролог: зберегти старе RBP
    mov rbp, rsp                ; RBP — опорна точка кадру
    sub rsp, 16                 ; місце для двох локальних змінних

    mov rax, rcx
    add rax, rdx
    mov [rbp - 8], rax          ; sum = a + b
    mov rax, rcx
    sub rax, r8
    mov [rbp - 16], rax         ; diff = a - c

    mov rax, [rbp - 8]
    imul rax, [rbp - 16]        ; rax = sum * diff

    mov rsp, rbp                ; епілог: звільнити локальні
    pop rbp                     ; повернути старе RBP
    ret
calc ENDP

END
