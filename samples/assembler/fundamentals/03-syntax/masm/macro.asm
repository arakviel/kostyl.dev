; calc(a, b, c) = a + b + c + RATE + 3 + 4
RATE        EQU 20                  ; стала: другий раз не визначається
step        = 3                     ; лічильник часу асемблювання: можна змінювати

sum3 MACRO dest, x, y, z            ; макрос із чотирма параметрами
    mov dest, x
    add dest, y
    add dest, z
ENDM

.code

calc PROC
    sum3 rax, rcx, rdx, r8          ; замість рядка з'являться три інструкції
    add rax, RATE                   ; + 20
    add rax, step                   ; + 3
step = step + 1
    add rax, step                   ; + 4
    ret
calc ENDP

END
