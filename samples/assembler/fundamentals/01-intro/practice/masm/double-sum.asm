; calc(a, b, c) = 2*(a + b) - c
.code

calc PROC
    mov rax, rcx        ; rax = a
    add rax, rdx        ; rax = a + b
    add rax, rax        ; rax = 2(a + b)
    sub rax, r8         ; rax = 2(a + b) - c
    ret
calc ENDP

END
