; те саме, що hamming: повторів стільки, скільки одиниць
section .text
global calc

calc:
    mov r9, rdi
    xor r9, rsi             ; одиниці там, де біти різні
    mov rax, 0
    test r9, r9
    jz .done                ; числа однакові
.next:
    inc rax                 ; є ще одна одиниця
    lea r10, [r9-1]         ; r10 = r9 - 1
    and r9, r10             ; прибрати наймолодшу одиницю
    jnz .next               ; and уже встановив ZF
.done:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
