; calc(a, b, r, n): r = a + b для чисел із n слів по 64 біти
.code

calc PROC
    mov r10, 0              ; номер слова
    clc                     ; CF = 0 для наймолодшого слова
next:
    mov rax, [rcx+r10*8]
    adc rax, [rdx+r10*8]    ; слово a + слово b + CF
    mov [r8+r10*8], rax     ; результат; CF не змінився
    inc r10                 ; inc не чіпає CF
    dec r9                  ; dec теж; ZF = 1 після останнього слова
    jnz next
    mov rax, 0
    adc rax, 0              ; повернути останнє перенесення
    ret
calc ENDP

END
