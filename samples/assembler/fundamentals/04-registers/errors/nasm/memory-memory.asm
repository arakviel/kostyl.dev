; обидва операнди в пам'яті
default rel

section .data
total:  dq 100
visits: dq 7

section .text
global calc

calc:
    mov qword [total], [visits]  ; помилка: пам'ять — пам'ять
    mov rax, [total]
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
