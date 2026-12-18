; calc(radius) = площа круга
default rel

section .rodata
pi: dq 3.14159265358979

section .text
global calc

calc:                           ; radius у XMM0
    mulsd xmm0, xmm0            ; radius * radius
    mulsd xmm0, [pi]
    ret                         ; результат уже в XMM0

section .note.GNU-stack noalloc noexec nowrite progbits
