// calc(i) = numbers[i]: базовий регістр та індекс зі зсувом
    .data
    .balign 8
numbers:
    .quad 10, 20, 30, 40, 50, 60

    .text
    .global calc

calc:
    adrp x8, numbers
    add x8, x8, :lo12:numbers       // x8 = адреса масиву
    ldr x0, [x8, x0, lsl #3]        // x8 + i * 8
    ret
