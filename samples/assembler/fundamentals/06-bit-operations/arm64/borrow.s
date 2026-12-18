// calc(a, b, c): прапорець C після a - b, ARM64 (AArch64), синтаксис GNU as
    .text
    .global calc
calc:
    subs x9, x0, x1             // a - b, змінити прапорці
    adc x0, xzr, xzr            // x0 = C
    ret
    .section .note.GNU-stack,"",@progbits
