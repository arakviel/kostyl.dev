// calc() = 2 * (a + b), ARM64
    .text
    .global calc
calc:
    add x0, x0, x1          // x0 = a + b
    add x0, x0, x0          // x0 = 2 * (a + b)
    ret
    .section .note.GNU-stack,"",@progbits
