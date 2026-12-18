; помилка: cli у звичайній програмі
section .text
global calc

calc:
    cli                             ; заборонити переривання: право лише в ядра
    mov rax, rdi
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
