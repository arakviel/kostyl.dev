; дільник дорівнює нулю
.code

calc PROC
    mov rax, rcx            ; rax = a
    mov r9, 0               ; дільник
    cqo
    idiv r9                 ; помилка під час виконання
    ret
calc ENDP

END
