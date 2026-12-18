// calc(a, b, c): друкує рядок системним викликом write, ARM64 (AArch64), синтаксис GNU as
    .data
message:
    .ascii "hello from asm\n"

    .text
    .global calc
calc:
    mov x0, 1                       // 1: дескриптор stdout
    adrp x1, message                // 2: адреса тексту
    add x1, x1, :lo12:message
    mov x2, 15                      // 3: скільки байтів
    mov x8, 64                      // номер системного виклику write
    svc 0                           // виклик ядра
    ret                             // x0 = результат
    .section .note.GNU-stack,"",@progbits
