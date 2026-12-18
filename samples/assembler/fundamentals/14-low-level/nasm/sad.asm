; unsigned sad16(const uint8_t* a, const uint8_t* b)    RDI = a, RSI = b
; Сума модулів різниць 16 байтів: основна операція пошуку руху у відеокодеках.
section .text
global sad16

sad16:
    movdqu xmm0, [rdi]              ; 16 байтів першого блока
    movdqu xmm1, [rsi]              ; 16 байтів другого блока
    psadbw xmm0, xmm1               ; у кожній половині регістра: сума 8 модулів різниць
    movhlps xmm1, xmm0              ; старша половина -> молодша частина xmm1
    paddq xmm0, xmm1                ; сума двох половин у молодших 64 бітах
    movd eax, xmm0                  ; результат: до 16 * 255 = 4080
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
