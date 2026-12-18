// calc(a, b, c): перенесення під час (2^64 - 1) + a, ARM64 (AArch64), синтаксис GNU as
    .text
    .global calc
calc:
    mov x9, #-1                 // усі 64 біти дорівнюють 1
    adds x9, x9, x0             // суфікс s: змінити прапорці
    adc x0, xzr, xzr            // x0 = 0 + 0 + C
    ret
    .section .note.GNU-stack,"",@progbits
