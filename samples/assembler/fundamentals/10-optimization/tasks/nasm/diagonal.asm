; сума головної діагоналі: крок покажчика замість множення
default rel
section .text
global calc

calc:
    lea r8, [rsi*8+8]               ; крок по діагоналі: (n + 1) * 8 байтів
    xor eax, eax
.again:
    add rax, [rdi]
    add rdi, r8
    dec rsi
    jnz .again
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
