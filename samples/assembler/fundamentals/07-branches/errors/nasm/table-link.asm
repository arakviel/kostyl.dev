; адреса таблиці разом з індексом не лінкується
default rel

section .text
global calc

calc:
    jmp [table + rdi*8]             ; помилка лінкування
.one:
    mov rax, 1
    ret

section .data
table: dq calc.one

section .note.GNU-stack noalloc noexec nowrite progbits
