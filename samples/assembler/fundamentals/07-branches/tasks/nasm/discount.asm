; calc(total, card) = знижка: 20 %, якщо total >= 5000 або (total >= 1000 і є картка)
section .text
global calc

calc:
    mov rax, 0                      ; знижка 0 %
    cmp rdi, 5000
    jge .give                       ; total >= 5000 || ...
    cmp rdi, 1000
    jl .finish                      ; (total >= 1000 &&
    cmp rsi, 0
    je .finish                      ;  card != 0)
.give:
    mov rax, 20
.finish:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
