; помилка: переривання DOS у 64-бітній програмі
default rel

section .data
message:    db "hello$"

section .text
global calc

calc:
    lea rdx, [message]
    mov ah, 9                       ; DOS: вивести рядок
    int 0x21
    mov rax, rdi
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
