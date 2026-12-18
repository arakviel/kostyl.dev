; помилка build: ім'я масиву разом з індексним регістром
default rel

section .data
numbers:    dd 10, 20, 30, 40, 50, 60, 70, 80

section .text
global calc

calc:
    mov eax, [numbers + rdi*4]      ; абсолютна 32-бітна адреса
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
