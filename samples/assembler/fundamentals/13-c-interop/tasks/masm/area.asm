; calc(radius) = площа круга
.data
pi REAL8 3.14159265358979

.code

calc PROC                       ; radius у XMM0
    mulsd xmm0, xmm0            ; radius * radius
    mulsd xmm0, [pi]
    ret                         ; результат уже в XMM0
calc ENDP

END
