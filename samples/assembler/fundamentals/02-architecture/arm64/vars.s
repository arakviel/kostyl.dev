// calc() = delta + year + visits + total, ARM64 (AArch64), синтаксис GNU as
    .data
delta:  .byte -5
    .balign 2
year:   .hword 2026
    .balign 4
visits: .word 100000
    .balign 8
total:  .quad 5000000000

    .text
    .global calc
calc:
    adrp x9, delta
    add x9, x9, :lo12:delta
    ldrsb x0, [x9]              // x0 = delta зі знаком
    adrp x9, year
    ldrsh x10, [x9, :lo12:year] // x10 = year
    add x0, x0, x10
    adrp x9, visits
    ldrsw x10, [x9, :lo12:visits]
    add x0, x0, x10
    adrp x9, total
    ldr x10, [x9, :lo12:total]  // ldr читає всі 8 байтів
    add x0, x0, x10
    ret
    .section .note.GNU-stack,"",@progbits
