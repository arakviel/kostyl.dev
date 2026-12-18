// calc(a, b, c) = a + b - c і друк виразу функцією printf
.text
.global calc

calc:
    stp x29, x30, [sp, -32]!    // зберегти FP і LR: bl змінить x30
    mov x29, sp
    add x3, x0, x1
    sub x3, x3, x2
    str x3, [sp, 16]            // результат
    mov x4, x3                  // 5-й аргумент
    mov x3, x2                  // 4-й: c
    mov x2, x1                  // 3-й: b
    mov x1, x0                  // 2-й: a
    adrp x0, fmt                // 1-й: адреса рядка формату
    add x0, x0, :lo12:fmt
    bl printf
    ldr x0, [sp, 16]
    ldp x29, x30, [sp], 32
    ret

.section .rodata
fmt:
    .asciz "%ld + %ld - %ld = %ld\n"
