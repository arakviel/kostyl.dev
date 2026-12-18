; calc(text, i) = байт рядка з номером i
.code

calc PROC
    movzx eax, BYTE PTR [rcx + rdx]     ; один символ ASCII займає 1 байт
    ret
calc ENDP

END
