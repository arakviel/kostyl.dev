; calc(a, b, c) = c - a - b
.code

calc PROC
    mov rax, r8         ; rax = c
    sub rax, rcx        ; rax = c - a
    sub rax, rdx        ; rax = c - a - b
    ret
calc ENDP

END
