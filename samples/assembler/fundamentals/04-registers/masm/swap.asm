; calc(a, b, c) = b - a: xchg міняє значення місцями
.code

calc PROC
    mov rax, rcx            ; rax = a
    xchg rax, rdx           ; rax = b, rdx = a
    sub rax, rdx            ; rax = b - a
    ret
calc ENDP

END
