// calc(a, b, c) = a % b, ARM64 (AArch64), синтаксис GNU as
    .text
    .global calc
calc:
    sdiv x9, x0, x1             // x9 = a / b
    msub x0, x9, x1, x0         // x0 = a - x9 * b, тобто остача
    ret
    .section .note.GNU-stack,"",@progbits
