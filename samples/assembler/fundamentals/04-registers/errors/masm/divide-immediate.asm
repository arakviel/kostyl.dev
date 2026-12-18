; дільник числом
.code

calc PROC
    mov rax, rcx
    cqo
    idiv 7                  ; помилка: idiv не приймає число
    ret
calc ENDP

END
