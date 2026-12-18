// calc(a, b, c) = найбільше з трьох чисел, ARM64 (AArch64), синтаксис GNU as
    .text
    .global calc
calc:
    cmp x0, x1                  // прапорці від a - b
    csel x0, x0, x1, gt         // x0 = a > b ? a : b
    cmp x0, x2
    csel x0, x0, x2, gt         // x0 = x0 > c ? x0 : c
    ret
    .section .note.GNU-stack,"",@progbits
