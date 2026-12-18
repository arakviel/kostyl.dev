; помилка під час запуску: читання за адресою 0
section .text
global calc

calc:
    mov rax, 0
    mov rax, [rax]
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
