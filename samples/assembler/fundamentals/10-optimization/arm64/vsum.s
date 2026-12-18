// calc(n, b, c) = 1 + 2 + ... + n, ARM64 (AArch64) NEON, по два 64-бітні числа; b і c не використані
    .text
    .global calc
calc:
    movi v2.2d, #0              // дві суми = 0
    mov x2, #1
    fmov d0, x2                 // v0 = {1, 0}
    mov x2, #2
    ins v0.d[1], x2             // v0 = {1, 2}: поточні числа
    dup v1.2d, x2               // v1 = {2, 2}: крок
    lsr x3, x0, #1              // x3 = кількість пар
    cbz x3, tail
pair:
    add v2.2d, v2.2d, v0.2d     // два додавання однією інструкцією
    add v0.2d, v0.2d, v1.2d
    subs x3, x3, #1             // відняти й виставити прапорці
    b.ne pair
tail:
    addp d2, v2.2d              // скласти обидві суми
    fmov x1, d2
    tst x0, #1                  // n непарне?
    add x3, x1, x0
    csel x0, x3, x1, ne         // тоді додати останнє число
    ret
    .section .note.GNU-stack,"",@progbits
