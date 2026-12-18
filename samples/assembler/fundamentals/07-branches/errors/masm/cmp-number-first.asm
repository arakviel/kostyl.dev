; число не може бути першим операндом cmp
.code

calc PROC
    mov rax, 0
    cmp 5, rcx                      ; помилка: перший операнд - регістр або пам'ять
    ret
calc ENDP

END
