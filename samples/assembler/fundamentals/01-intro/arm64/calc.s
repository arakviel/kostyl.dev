// calc(a, b, c) = a + b - c, ARM64 (AArch64), синтаксис GNU as
    .text
    .global calc
calc:
    add x0, x0, x1          // x0 = a + b
    sub x0, x0, x2          // x0 = a + b - c
    ret
    .section .note.GNU-stack,"",@progbits
