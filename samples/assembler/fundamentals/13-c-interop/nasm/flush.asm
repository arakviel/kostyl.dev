; те саме з fflush(NULL): буфер бібліотеки C спорожнюється перед syscall
default rel
extern printf
extern fflush

section .rodata
first:      db "first: printf", 10, 0
second:     db "second: syscall", 10
SECOND_LEN  equ $ - second

section .text
global calc

calc:
    sub rsp, 8
    lea rdi, [first]
    xor eax, eax
    call printf wrt ..plt           ; текст потрапляє в буфер бібліотеки C
    xor edi, edi                    ; NULL: усі потоки виведення
    call fflush wrt ..plt
    mov eax, 1                      ; write
    mov edi, 1                      ; stdout
    lea rsi, [second]
    mov edx, SECOND_LEN
    syscall                         ; текст іде в ядро одразу
    xor eax, eax
    add rsp, 8
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
