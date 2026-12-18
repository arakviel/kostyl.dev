; calc(a, b, c) = b - a + 1 без sub
.code

calc PROC
    mov rax, rcx            ; rax = a
    neg rax                 ; rax = -a
    add rax, rdx            ; rax = b - a
    inc rax
    ret
calc ENDP

END
