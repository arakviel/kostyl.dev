; дільник числом
section .text
global calc

calc:
    mov rax, rdi
    cqo
    idiv 7                  ; помилка: idiv не приймає число
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
