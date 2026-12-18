; calc(a, b, c) = (a + b) * (b + c) * (c + a), три локальні змінні
.code

calc PROC
    push rbp
    mov rbp, rsp
    sub rsp, 32                 ; три змінні по 8 байтів, кратно 16

    mov rax, rcx
    add rax, rdx
    mov [rbp - 8], rax          ; ab = a + b
    mov rax, rdx
    add rax, r8
    mov [rbp - 16], rax         ; bc = b + c
    mov rax, r8
    add rax, rcx
    mov [rbp - 24], rax         ; ca = c + a

    mov rax, [rbp - 8]
    imul rax, [rbp - 16]
    imul rax, [rbp - 24]

    mov rsp, rbp
    pop rbp
    ret
calc ENDP

END
