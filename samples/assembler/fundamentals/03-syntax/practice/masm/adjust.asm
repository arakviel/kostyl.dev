; calc(a, b, c) = a + 100 - c, двома викликами одного макросу
adjust MACRO dest, plus, minus
    add dest, plus
    sub dest, minus
ENDM

.code

calc PROC
    mov rax, rcx                    ; rax = a
    adjust rax, rdx, r8             ; rax = a + b - c
    adjust rax, 100, rdx            ; rax = a + 100 - c
    ret
calc ENDP

END
