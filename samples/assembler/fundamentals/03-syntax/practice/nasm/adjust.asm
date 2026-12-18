; calc(a, b, c) = a + 100 - c, двома викликами одного макросу
%macro adjust 3
    add %1, %2
    sub %1, %3
%endmacro

section .text
global calc

calc:
    mov rax, rdi                    ; rax = a
    adjust rax, rsi, rdx            ; rax = a + b - c
    adjust rax, 100, rsi            ; rax = a + 100 - c
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
