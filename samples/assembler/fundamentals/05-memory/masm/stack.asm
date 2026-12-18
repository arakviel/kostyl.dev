; calc(a, b, c) = c - b + a: значення проходять через стек
.code

calc PROC
    push rcx                ; покласти a
    push rdx                ; покласти b
    push r8                 ; покласти c
    pop rax                 ; rax = c (останнє покладене)
    pop r9                  ; r9 = b
    sub rax, r9             ; rax = c - b
    pop r9                  ; r9 = a
    add rax, r9             ; rax = c - b + a
    ret
calc ENDP

END
