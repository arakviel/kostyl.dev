// calc(a, b, c) = (a + b) * c: локальна змінна на стеку та виклик процедури
    .data
    .balign 8
numbers:
    .quad 10, 20, 30, 40

    .text
    .global calc

calc:
    stp x29, x30, [sp, #-32]!       // зберегти кадр і адресу повернення
    mov x29, sp
    str x2, [x29, #16]              // локальна змінна: c
    bl add_two                      // адреса повернення потрапляє в x30
    ldr x1, [x29, #16]
    mul x0, x0, x1
    ldp x29, x30, [sp], #32         // відновити й звільнити 32 байти
    ret

add_two:
    add x0, x0, x1
    ret
