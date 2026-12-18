; calc(a, b, c): друкує, чи від'ємне a, і повертає кількість записаних байтів
default rel

section .data
negative:       db "negative", 10
NEGATIVE_LEN    equ $ - negative
positive:       db "not negative", 10
POSITIVE_LEN    equ $ - positive

section .text
global calc

calc:
    lea rsi, [positive]
    mov edx, POSITIVE_LEN
    cmp rdi, 0                      ; a ще в RDI
    jge .write
    lea rsi, [negative]
    mov edx, NEGATIVE_LEN
.write:
    mov eax, 1                      ; write
    mov edi, 1                      ; stdout: тепер RDI можна зайняти
    syscall
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
