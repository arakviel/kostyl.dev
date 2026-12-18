; прапорці після 8-бітних add та sub: calc(a, b) і diff(a, b) повертають RFLAGS
section .text
global calc
global diff

calc:
    mov al, dil             ; al = a
    add al, sil             ; a + b у байті
    pushfq                  ; покласти RFLAGS у стек
    pop rax                 ; і забрати в rax
    ret

diff:
    mov al, dil             ; al = a
    sub al, sil             ; a - b у байті
    pushfq                  ; покласти RFLAGS у стек
    pop rax                 ; і забрати в rax
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
