; прапорці після 8-бітних add та sub: calc(a, b) і diff(a, b) повертають RFLAGS
.code

calc PROC
    mov al, cl              ; al = a
    add al, dl              ; a + b у байті
    pushfq                  ; покласти RFLAGS у стек
    pop rax                 ; і забрати в rax
    ret
calc ENDP

diff PROC
    mov al, cl              ; al = a
    sub al, dl              ; a - b у байті
    pushfq                  ; покласти RFLAGS у стек
    pop rax                 ; і забрати в rax
    ret
diff ENDP

END
