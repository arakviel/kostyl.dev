; idiv без підготовки rdx: у rdx лишився параметр
section .text
global calc

calc:
    mov rax, rdi            ; rax = a
    mov r9, 2
    idiv r9                 ; помилка: немає cqo
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
