; calc(sum, limit, fee): якщо sum < limit, додати доставку fee
section .text
global calc

calc:
    mov rax, rdi            ; rax = sum
    cmp rdi, rsi            ; порівняти sum і limit
    jge .done               ; sum >= limit: доставка безкоштовна
    add rax, rdx            ; виконується лише коли sum < limit
.done:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
