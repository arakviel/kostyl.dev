; між add і adc стоїть інструкція, яка змінює CF
section .text
global calc

calc:
    mov rax, -1             ; молодша половина числа
    mov rdx, 0              ; старша половина
    mov r9, 0
    add rax, rdi            ; перенесення в CF
    add r9, 1               ; помилка: add стирає CF
    adc rdx, 0              ; перенесення вже втрачено
    mov rax, rdx
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
