; calc(a, b, c) = a; прапорці після cmp a, b видно в дебагері
.code

calc PROC
    mov rax, rcx                    ; rax = a
    cmp rax, rdx                    ; a - b: результат відкидається, прапорці лишаються
    ret
calc ENDP

END
