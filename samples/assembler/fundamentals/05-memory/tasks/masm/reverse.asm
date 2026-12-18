; calc(a, b, c) = 100*c + 10*b + a: a і c міняються місцями через стек
.code

calc PROC
    push rcx
    push r8
    pop rcx                 ; rcx = c
    pop r8                  ; r8 = a
    imul rax, rcx, 100
    imul rdx, rdx, 10
    add rax, rdx
    add rax, r8
    ret
calc ENDP

END
