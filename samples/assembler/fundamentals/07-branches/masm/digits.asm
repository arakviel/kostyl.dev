; calc(text) = кількість цифр у рядку, що закінчується нулем
.code

calc PROC
    mov rax, 0                      ; лічильник
check:
    movzx r8d, byte ptr [rcx]       ; черговий символ
    test r8d, r8d
    jz finish                       ; нульовий байт - кінець рядка
    sub r8d, '0'                    ; '0'..'9' -> 0..9
    cmp r8d, 9
    ja next_char                    ; без знака більше 9: не цифра
    inc rax
next_char:
    inc rcx
    jmp check
finish:
    ret
calc ENDP

END
