; calc(km, limit, price): кілометри понад limit коштують удвічі дорожче
.code

calc PROC
    cmp rcx, rdx            ; km і limit
    jg long_trip            ; km > limit: перейти до гілки else
    mov rax, rcx            ; гілка then: km * price
    imul rax, r8
    jmp done                ; обійти гілку else
long_trip:
    mov rax, rcx
    sub rax, rdx            ; понад limit
    add rax, rax            ; ці кілометри рахуємо двічі
    add rax, rdx            ; limit + 2 * (km - limit)
    imul rax, r8
done:
    ret
calc ENDP

END
