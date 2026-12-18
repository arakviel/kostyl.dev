; calc(a, b, c) = (a + b + c) / 3
.code

calc PROC
    mov rax, rcx
    add rax, rdx
    add rax, r8             ; rax = a + b + c
    cqo                     ; rdx:rax = сума зі знаком
    mov r9, 3
    idiv r9
    ret
calc ENDP

END
