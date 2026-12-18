; calc(x, lo, hi) = x, обмежене відрізком [lo; hi]
.code

calc PROC
    mov rax, rcx                    ; rax = x
    cmp rax, rdx
    cmovl rax, rdx                  ; if (x < lo) rax = lo
    cmp rax, r8
    cmovg rax, r8                   ; if (rax > hi) rax = hi
    ret
calc ENDP

END
