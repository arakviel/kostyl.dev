; calc(a, b) = кількість бітів, якими відрізняються a і b
.code

calc PROC
    mov r9, rcx
    xor r9, rdx             ; одиниці там, де біти a і b різні
    mov rax, 0              ; лічильник одиниць
next:
    shr r9, 1               ; молодший біт переходить у CF
    adc rax, 0              ; rax = rax + CF
    test r9, r9             ; чи лишилися одиниці?
    jnz next
    ret
calc ENDP

END
