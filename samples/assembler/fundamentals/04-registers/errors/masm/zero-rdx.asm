; rdx обнулено замість cqo: хибно для від'ємного діленого
.code

calc PROC
    mov rax, -17            ; ділене
    mov rdx, 0              ; помилка: перед idiv потрібна cqo
    mov r9, 5
    idiv r9
    ret
calc ENDP

END
