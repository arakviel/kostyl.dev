; calc(a, b, c) = 1, якщо з відрізків a, b, c можна скласти трикутник, інакше 0
.code

calc PROC
    lea rax, [rcx + rdx]
    cmp rax, r8
    setg r9b                        ; r9b = a + b > c
    lea rax, [rcx + r8]
    cmp rax, rdx
    setg r10b                       ; r10b = a + c > b
    lea rax, [rdx + r8]
    cmp rax, rcx
    setg r11b                       ; r11b = b + c > a
    and r9b, r10b                   ; усі три умови одразу
    and r9b, r11b
    movzx rax, r9b                  ; 0 або 1 у всьому rax
    ret
calc ENDP

END
