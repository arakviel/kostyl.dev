; calc(a, b, c) = a + b + c + DELIVERY - DISCOUNT
DELIVERY    EQU 70
DISCOUNT    EQU 15

.code

calc PROC
    mov rax, rcx
    add rax, rdx
    add rax, r8
    add rax, DELIVERY
    sub rax, DISCOUNT
    ret
calc ENDP

END
