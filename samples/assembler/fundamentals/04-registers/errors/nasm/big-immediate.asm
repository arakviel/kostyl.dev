; число не вміщується в 32 біти
section .text
global calc

calc:
    mov rax, rdi
    add rax, 5000000000     ; помилка: константа add має лише 32 біти
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
