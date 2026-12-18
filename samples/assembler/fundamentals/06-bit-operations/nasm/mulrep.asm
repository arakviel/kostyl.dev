; calc(a, b) = a * b повторним додаванням, b >= 0
section .text
global calc

calc:
    mov rax, 0              ; накопичена сума
    mov r9, rsi             ; лічильник = b
    test r9, r9             ; b = 0?
    jz .done                ; тоді жодного повтору
.next:
    add rax, rdi            ; тіло циклу: ще раз додати a
    dec r9                  ; одним повтором менше; ZF = 1, коли 0
    jnz .next               ; поки лічильник не нуль
.done:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
