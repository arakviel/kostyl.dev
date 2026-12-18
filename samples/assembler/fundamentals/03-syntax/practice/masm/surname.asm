; calc() = довжина прізвища без нуля + розмір масиву marks
.data
surname     BYTE  "Shevchenko", 0
surnameLen  EQU   $ - surname - 1

.data?
marks       WORD  30 DUP(?)

.code

calc PROC
    mov rax, surnameLen             ; 10
    add rax, SIZEOF marks           ; + 60
    ret
calc ENDP

END
