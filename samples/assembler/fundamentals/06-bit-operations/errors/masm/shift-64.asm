; зсув 64-бітного регістра на 64 позиції
.code

calc PROC
    mov rax, rcx
    shl rax, 64             ; процесор бере лише 6 молодших бітів: 64 -> 0
    ret
calc ENDP

END
