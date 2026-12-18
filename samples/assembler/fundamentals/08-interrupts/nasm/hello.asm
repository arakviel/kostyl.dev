; calc(a, b, c): друкує рядок системним викликом write, повертає кількість записаних байтів
default rel

section .data
message:    db "hello from asm", 10
MESSAGE_LEN equ $ - message

section .text
global calc

calc:
    mov eax, 1                      ; номер системного виклику write
    mov edi, 1                      ; 1: дескриптор stdout
    lea rsi, [message]              ; 2: адреса тексту
    mov edx, MESSAGE_LEN            ; 3: скільки байтів
    syscall                         ; передати керування ядру
    ret                             ; rax = результат ядра

section .note.GNU-stack noalloc noexec nowrite progbits
