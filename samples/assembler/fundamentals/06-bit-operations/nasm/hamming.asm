; calc(a, b) = кількість бітів, якими відрізняються a і b
section .text
global calc

calc:
    mov r9, rdi
    xor r9, rsi             ; одиниці там, де біти a і b різні
    mov rax, 0              ; лічильник одиниць
.next:
    shr r9, 1               ; молодший біт переходить у CF
    adc rax, 0              ; rax = rax + CF
    test r9, r9             ; чи лишилися одиниці?
    jnz .next
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
