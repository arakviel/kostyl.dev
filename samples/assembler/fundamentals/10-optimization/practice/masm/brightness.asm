; обмежити кожен елемент діапазоном 0..255 без переходів за даними
.code

calc PROC
    xor r8d, r8d                    ; номер
    mov r10d, 255
    xor r11d, r11d                  ; нуль для cmov
    jmp check
again:
    mov eax, [rcx+r8*4]
    cmp eax, r10d
    cmovg eax, r10d                 ; більше 255 -> 255
    cmp eax, r11d
    cmovl eax, r11d                 ; менше 0 -> 0
    mov [rcx+r8*4], eax
    inc r8
check:
    cmp r8, rdx
    jb again
    ret
calc ENDP

END
