; calc(a, b, c) = 3*a + b + 10 двома інструкціями lea
.code

calc PROC
    lea rax, [rcx + rcx*2]  ; rax = 3*a
    lea rax, [rax + rdx + 10]
    ret
calc ENDP

END
