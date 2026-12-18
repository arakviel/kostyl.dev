; число не може бути першим операндом cmp
section .text
global calc

calc:
    mov rax, 0
    cmp 5, rdi                      ; помилка: перший операнд - регістр або пам'ять
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
