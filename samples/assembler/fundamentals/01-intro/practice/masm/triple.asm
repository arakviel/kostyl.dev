; calc(a, b, c) = 3*a - b, параметр c не використовується
.code

calc PROC
    mov rax, rcx        ; rax = a
    add rax, rcx        ; rax = 2a
    add rax, rcx        ; rax = 3a
    sub rax, rdx        ; rax = 3a - b
    ret
calc ENDP

END
