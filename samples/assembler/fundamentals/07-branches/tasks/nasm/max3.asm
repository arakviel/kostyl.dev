; calc(a, b, c) = найбільше з трьох чисел без переходів
section .text
global calc

calc:
    mov rax, rdi
    cmp rax, rsi
    cmovl rax, rsi                  ; rax = max(a, b)
    cmp rax, rdx
    cmovl rax, rdx                  ; rax = max(rax, c)
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
