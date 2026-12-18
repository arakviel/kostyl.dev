; між add і adc стоїть інструкція, яка змінює CF
.code

calc PROC
    mov rax, -1             ; молодша половина числа
    mov rdx, 0              ; старша половина
    mov r9, 0
    add rax, rcx            ; перенесення в CF
    add r9, 1               ; помилка: add стирає CF
    adc rdx, 0              ; перенесення вже втрачено
    mov rax, rdx
    ret
calc ENDP

END
