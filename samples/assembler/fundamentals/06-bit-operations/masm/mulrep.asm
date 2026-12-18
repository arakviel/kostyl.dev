; calc(a, b) = a * b повторним додаванням, b >= 0
.code

calc PROC
    mov rax, 0              ; накопичена сума
    mov r9, rdx             ; лічильник = b
    test r9, r9             ; b = 0?
    jz done                 ; тоді жодного повтору
next:
    add rax, rcx            ; тіло циклу: ще раз додати a
    dec r9                  ; одним повтором менше; ZF = 1, коли 0
    jnz next                ; поки лічильник не нуль
done:
    ret
calc ENDP

END
