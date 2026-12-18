; calc(a, b, c) = 5*a + 4*b - 1 без add, sub та imul
.code

calc PROC
    lea rax, [rcx + rcx*4]  ; rax = 5*a
    lea rax, [rax + rdx*4 - 1]
    ret
calc ENDP

END
