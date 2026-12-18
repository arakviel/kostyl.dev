; calc(a, b, c): пише рядок у дескриптор a; у разі помилки ядро повертає мінус код помилки
default rel

section .data
message:    db "text", 10
MESSAGE_LEN equ $ - message

section .text
global calc

calc:
    mov eax, 1                      ; write
    lea rsi, [message]              ; a вже в RDI: це дескриптор
    mov edx, MESSAGE_LEN
    syscall
    ret                             ; від'ємне значення rax: помилка

section .note.GNU-stack noalloc noexec nowrite progbits
