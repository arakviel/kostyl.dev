; calc() = розмір рядка title1 + розмір масиву values
default rel

section .data
title1:       db "Assembly", 0
title_len     equ $ - title1

section .bss
values:       resq 10
values_size   equ $ - values

section .text
global calc

calc:
    mov rax, title_len              ; 9
    add rax, values_size            ; + 80
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
