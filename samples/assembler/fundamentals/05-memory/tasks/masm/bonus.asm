; calc(n, min, price): n * price, а при n >= min одна одиниця безкоштовно
.code

calc PROC
    mov rax, rcx
    imul rax, r8            ; rax = n * price
    cmp rcx, rdx
    jl done                 ; n < min: знижки немає
    sub rax, r8
done:
    ret
calc ENDP

END
