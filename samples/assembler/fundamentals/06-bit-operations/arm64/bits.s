// calc(a, b, c) = ((a << 4) | b) & ~c, ARM64 (AArch64), синтаксис GNU as
    .text
    .global calc
calc:
    lsl x9, x0, #4              // x9 = a << 4
    orr x9, x9, x1              // x9 = x9 | b
    bic x0, x9, x2              // x0 = x9 & ~c (bit clear)
    ret
    .section .note.GNU-stack,"",@progbits
