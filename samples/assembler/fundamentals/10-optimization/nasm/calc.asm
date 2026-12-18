; a*b + c: мінімальна функція для main.cpp
default rel
section .text
global calc

calc:
    mov rax, rdi
    imul rax, rsi
    add rax, rdx
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
