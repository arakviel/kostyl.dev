; calc(a, b, c) = 4*a - b*b + c
.code

calc PROC
    lea rax, [rcx*4]        ; rax = 4*a
    imul rdx, rdx           ; rdx = b*b
    sub rax, rdx
    add rax, r8
    ret
calc ENDP

END
