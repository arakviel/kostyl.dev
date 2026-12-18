; calc(a, b, c): пише "warning" у потік помилок і повертає a
default rel

section .data
message:    db "warning", 10
MESSAGE_LEN equ $ - message

section .text
global calc

calc:
    push rdi                        ; a: RDI знадобиться для дескриптора
    mov eax, 1                      ; write
    mov edi, 2                      ; дескриптор stderr
    lea rsi, [message]
    mov edx, MESSAGE_LEN
    syscall
    pop rax                         ; результат calc = a
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
