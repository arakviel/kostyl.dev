; calc(debt, payment, fee) = скільки платежів закриє борг (payment > fee)
section .text
global calc

calc:
    mov rax, 0                      ; кількість платежів
    mov r9, rdi                     ; залишок боргу
.body:
    add r9, rdx                     ; комісія банку
    sub r9, rsi                     ; платіж
    inc rax
    cmp r9, 0
    jg .body                        ; do { ... } while (залишок > 0)
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
