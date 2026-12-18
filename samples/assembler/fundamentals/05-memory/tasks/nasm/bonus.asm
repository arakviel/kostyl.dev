; calc(n, min, price): n * price, а при n >= min одна одиниця безкоштовно
section .text
global calc

calc:
    mov rax, rdi
    imul rax, rdx           ; rax = n * price
    cmp rdi, rsi
    jl .done                ; n < min: знижки немає
    sub rax, rdx
.done:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
