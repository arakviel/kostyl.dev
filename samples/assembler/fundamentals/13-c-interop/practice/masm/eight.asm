; calc(a1, ..., a8) = a1 - a2 + a3 - a4 + a5 - a6 + a7 - a8
.code

calc PROC
    mov rax, rcx
    sub rax, rdx
    add rax, r8
    sub rax, r9
    add rax, [rsp+40]
    sub rax, [rsp+48]
    add rax, [rsp+56]
    sub rax, [rsp+64]
    ret
calc ENDP

END
