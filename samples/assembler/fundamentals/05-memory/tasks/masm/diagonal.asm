; calc() = table[0][0] + table[1][1] + table[2][2]
.data
table       DWORD 10, 11, 12, 13
            DWORD 20, 21, 22, 23
            DWORD 30, 31, 32, 33

.code

calc PROC
    lea r8, [table]
    mov eax, [r8]                   ; елемент 0
    add eax, [r8 + 20]              ; елемент 1*4 + 1 = 5
    add eax, [r8 + 40]              ; елемент 2*4 + 2 = 10
    ret
calc ENDP

END
