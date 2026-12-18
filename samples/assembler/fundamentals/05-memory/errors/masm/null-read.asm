; помилка під час запуску: читання за адресою 0
.code

calc PROC
    mov rax, 0
    mov rax, [rax]
    ret
calc ENDP

END
