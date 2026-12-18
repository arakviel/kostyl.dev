; cmovcc не приймає число
.code

calc PROC
    mov rax, rcx
    cmp rax, 10
    cmovg rax, 10                   ; помилка: джерело - регістр або пам'ять
    ret
calc ENDP

END
