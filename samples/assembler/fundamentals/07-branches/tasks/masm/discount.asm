; calc(total, card) = знижка: 20 %, якщо total >= 5000 або (total >= 1000 і є картка)
.code

calc PROC
    mov rax, 0                      ; знижка 0 %
    cmp rcx, 5000
    jge give                        ; total >= 5000 || ...
    cmp rcx, 1000
    jl finish                       ; (total >= 1000 &&
    cmp rdx, 0
    je finish                       ;  card != 0)
give:
    mov rax, 20
finish:
    ret
calc ENDP

END
