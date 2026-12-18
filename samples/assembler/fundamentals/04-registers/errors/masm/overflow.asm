; частка не вміщується в RAX
.code

calc PROC
    mov rax, 8000000000000000h  ; найменше число зі знаком
    mov r9, -1
    cqo
    idiv r9                     ; помилка: частка на 1 більша за найбільше число
    ret
calc ENDP

END
