; calc(month) = кількість днів у місяці невисокосного року; хибний номер - 0
section .text
global calc

calc:
    mov rax, rdi
    dec rax                         ; 1..12 -> 0..11
    cmp rax, 11
    ja .wrong                       ; без знака: менше 1 та більше 12
    cmp rdi, 2
    je .february
    cmp rdi, 4                      ; case 4, 6, 9, 11 - спільна гілка
    je .thirty
    cmp rdi, 6
    je .thirty
    cmp rdi, 9
    je .thirty
    cmp rdi, 11
    je .thirty
    mov rax, 31                     ; default
    ret
.february:
    mov rax, 28
    ret
.thirty:
    mov rax, 30
    ret
.wrong:
    mov rax, 0
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
