; calc(a, b, c) = a + b - c
.code

Calc PROC
    mov rax, rcx        ; rax = a
    add rax, rdx        ; rax = a + b
    sub rax, r8         ; rax = a + b - c
    ret
Calc ENDP

END
