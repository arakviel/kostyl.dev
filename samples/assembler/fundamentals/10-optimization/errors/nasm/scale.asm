; масштаб в адресі буває лише 1, 2, 4 або 8
default rel
section .text
global calc

calc:
    lea rax, [rdi*7]
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
