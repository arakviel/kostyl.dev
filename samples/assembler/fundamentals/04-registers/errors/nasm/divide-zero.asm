; дільник дорівнює нулю
section .text
global calc

calc:
    mov rax, rdi            ; rax = a
    mov r9, 0               ; дільник
    cqo
    idiv r9                 ; помилка під час виконання
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
