; кількість елементів >= limit без переходу за даними
.code

calc PROC
    xor eax, eax                    ; кількість
    xor r9d, r9d                    ; номер
again:
    cmp [rcx+r9*4], r8d             ; CF = 1, якщо елемент менший (без знака)
    cmc                             ; тепер CF = 1, якщо не менший
    adc rax, 0
    inc r9
    cmp r9, rdx
    jb again
    ret
calc ENDP

END
