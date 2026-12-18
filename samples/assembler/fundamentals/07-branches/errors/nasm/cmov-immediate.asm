; cmovcc не приймає число
section .text
global calc

calc:
    mov rax, rdi
    cmp rax, 10
    cmovg rax, 10                   ; помилка: джерело - регістр або пам'ять
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
