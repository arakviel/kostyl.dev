; calc(a, b, c) = старша половина 128-бітної суми a + b + c без знака
.code

calc PROC
    mov rax, rcx
    mov r9, 0               ; кількість перенесень
    add rax, rdx
    adc r9, 0
    add rax, r8
    adc r9, 0
    mov rax, r9
    ret
calc ENDP

END
