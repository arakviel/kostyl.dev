; calc(row, col) = table[row][col], у рядку 4 елементи
.data
table       DWORD 10, 11, 12, 13
            DWORD 20, 21, 22, 23
            DWORD 30, 31, 32, 33

.code

calc PROC
    lea r8, [table]                 ; r8 = адреса початку таблиці
    lea rax, [rcx*4 + rdx]          ; rax = row*4 + col: номер елемента
    mov eax, [r8 + rax*4]           ; кожен елемент займає 4 байти
    ret
calc ENDP

END
