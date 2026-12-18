; Point calc(Point p): поміняти x та y місцями
section .text
global calc

calc:
    mov rax, rdi                ; уся структура в RDI
    ror rax, 32                 ; обмін половинами
    ret                         ; 8-байтну структуру повертають у RAX

section .note.GNU-stack noalloc noexec nowrite progbits
