; calc(a, b, c) = bonus + bonus - c
default rel

extern bonus

section .text
global calc

calc:
    mov rax, [bonus]
    add rax, [bonus]
    sub rax, rdx                    ; - c
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
