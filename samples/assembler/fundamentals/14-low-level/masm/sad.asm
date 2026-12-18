; unsigned sad16(const uint8_t* a, const uint8_t* b)    RCX = a, RDX = b
; Сума модулів різниць 16 байтів: основна операція пошуку руху у відеокодеках.
.code

sad16 PROC
    movdqu xmm0, [rcx]              ; 16 байтів першого блока
    movdqu xmm1, [rdx]              ; 16 байтів другого блока
    psadbw xmm0, xmm1               ; у кожній половині регістра: сума 8 модулів різниць
    movhlps xmm1, xmm0              ; старша половина -> молодша частина xmm1
    paddq xmm0, xmm1                ; сума двох половин у молодших 64 бітах
    movd eax, xmm0                  ; результат: до 16 * 255 = 4080
    ret
sad16 ENDP

END
