; calc(km, limit, price): кілометри понад limit коштують удвічі дорожче
section .text
global calc

calc:
    cmp rdi, rsi            ; km і limit
    jg .long_trip           ; km > limit: перейти до гілки else
    mov rax, rdi            ; гілка then: km * price
    imul rax, rdx
    jmp .done               ; обійти гілку else
.long_trip:
    mov rax, rdi
    sub rax, rsi            ; понад limit
    add rax, rax            ; ці кілометри рахуємо двічі
    add rax, rsi            ; limit + 2 * (km - limit)
    imul rax, rdx
.done:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
