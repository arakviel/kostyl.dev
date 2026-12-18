; calc(score) = оцінка: 90 і більше - 5, від 75 - 4, від 60 - 3, інакше 2
section .text
global calc

calc:
    mov rax, 5
    cmp rdi, 90
    jge .finish                     ; score >= 90
    mov rax, 4                      ; mov не змінює прапорців
    cmp rdi, 75
    jge .finish                     ; score >= 75
    mov rax, 3
    cmp rdi, 60
    jge .finish                     ; score >= 60
    mov rax, 2
.finish:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
