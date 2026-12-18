; calc(a, b, c) = a; прапорці після cmp a, b видно в дебагері
section .text
global calc

calc:
    mov rax, rdi                    ; rax = a
    cmp rax, rsi                    ; a - b: результат відкидається, прапорці лишаються
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
