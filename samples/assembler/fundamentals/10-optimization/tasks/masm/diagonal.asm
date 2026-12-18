; сума головної діагоналі: крок покажчика замість множення
.code

calc PROC
    lea r8, [rdx*8+8]               ; крок по діагоналі: (n + 1) * 8 байтів
    xor eax, eax
again:
    add rax, [rcx]
    add rcx, r8
    dec rdx
    jnz again
    ret
calc ENDP

END
