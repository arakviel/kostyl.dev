; calc(a, b, c) = a + b - c
.code

calc PROC
    mov rax, rcx
    add rax, rdx
    sub rax, r8
    ret
calc ENDP

END
