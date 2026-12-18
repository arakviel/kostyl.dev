; calc(n, x, k, y) = n*x + k*y; n і k цілі, x і y типу double
.code

calc PROC
    cvtsi2sd xmm0, rcx          ; n: 1-й параметр, RCX
    mulsd xmm0, xmm1            ; x: 2-й параметр, XMM1
    cvtsi2sd xmm2, r8           ; k: 3-й параметр, R8
    mulsd xmm2, xmm3            ; y: 4-й параметр, XMM3
    addsd xmm0, xmm2            ; результат double повертають у XMM0
    ret
calc ENDP

END
