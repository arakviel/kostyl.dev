; idiv без підготовки rdx: у rdx лишився параметр
.code

calc PROC
    mov rax, rcx            ; rax = a
    mov r9, 2
    idiv r9                 ; помилка: немає cqo
    ret
calc ENDP

END
