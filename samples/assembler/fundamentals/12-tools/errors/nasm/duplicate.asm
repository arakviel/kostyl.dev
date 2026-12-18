; ім'я main уже є в програмі на C++
section .text
global calc
global main

calc:
    xor rax, rax
    ret

main:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
