; частка не вміщується в RAX
section .text
global calc

calc:
    mov rax, 0x8000000000000000 ; найменше число зі знаком
    mov r9, -1
    cqo
    idiv r9                     ; помилка: частка на 1 більша за найбільше число
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
