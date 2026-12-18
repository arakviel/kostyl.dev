// calc(a, b, c) = a / 0 на ARM64: винятку немає, результат 0
    .text
    .global calc
calc:
    mov x9, #0
    sdiv x0, x0, x9             // x0 = a / 0
    ret
    .section .note.GNU-stack,"",@progbits
