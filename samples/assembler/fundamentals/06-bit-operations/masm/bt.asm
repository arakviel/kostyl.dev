; calc(a, n) = біт n числа a (0 або 1)
.code

calc PROC
    mov rax, 0              ; відповідь
    bt rcx, rdx             ; CF = біт n числа a
    adc rax, 0              ; rax = CF
    ret
calc ENDP

END
