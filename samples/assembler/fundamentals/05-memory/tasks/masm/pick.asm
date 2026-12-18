; calc(i) = numbers[3] + numbers[i]
.data
numbers     DWORD 10, 20, 30, 40, 50

.code

calc PROC
    lea r8, [numbers]
    mov eax, [r8 + 12]              ; numbers[3]: зміщення 3 * 4
    add eax, [r8 + rcx*4]           ; numbers[i]
    ret
calc ENDP

END
