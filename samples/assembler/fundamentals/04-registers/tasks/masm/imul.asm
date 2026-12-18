; calc(a, b, c) = a*a + 10*b - c
.code

calc PROC
    mov rax, rcx            ; rax = a
    imul rax, rax           ; rax = a*a
    imul rdx, rdx, 10       ; rdx = 10*b
    add rax, rdx
    sub rax, r8
    ret
calc ENDP

END
