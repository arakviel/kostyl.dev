; calc(a) = кількість нульових бітів у a
.code

calc PROC
    popcnt r9, rcx          ; одиниць
    mov rax, 64
    sub rax, r9             ; нулів = 64 - одиниць
    ret
calc ENDP

END
