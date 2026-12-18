; calc(a) = найбільше кратне 16, не більше за a
section .text
global calc

calc:
    mov rax, rdi
    and rax, -16            ; обнулити 4 молодші біти
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
