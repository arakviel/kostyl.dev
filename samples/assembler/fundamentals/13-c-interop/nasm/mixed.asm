; calc(n, x, k, y) = n*x + k*y; n і k цілі, x і y типу double
section .text
global calc

calc:
    cvtsi2sd xmm2, rdi          ; n: 1-й цілий, RDI
    mulsd xmm2, xmm0            ; x: 1-й дійсний, XMM0
    cvtsi2sd xmm3, rsi          ; k: 2-й цілий, RSI
    mulsd xmm3, xmm1            ; y: 2-й дійсний, XMM1
    addsd xmm2, xmm3
    movsd xmm0, xmm2            ; результат double повертають у XMM0
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
