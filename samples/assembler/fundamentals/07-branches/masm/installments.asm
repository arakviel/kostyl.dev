; calc(debt, payment, fee) = скільки платежів закриє борг (payment > fee)
.code

calc PROC
    mov rax, 0                      ; кількість платежів
    mov r9, rcx                     ; залишок боргу
body:
    add r9, r8                      ; комісія банку
    sub r9, rdx                     ; платіж
    inc rax
    cmp r9, 0
    jg body                         ; do { ... } while (залишок > 0)
    ret
calc ENDP

END
