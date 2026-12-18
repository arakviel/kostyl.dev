; calc(row) = сума чотирьох елементів рядка таблиці, або 0 для неіснуючого рядка
.data
table       DWORD 10, 11, 12, 13
            DWORD 20, 21, 22, 23
            DWORD 30, 31, 32, 33

.code

calc PROC
    cmp rcx, 3
    jae outside
    imul rcx, rcx, 16           ; рядок: 4 елементи по 4 байти
    lea r8, [table]
    add r8, rcx                 ; r8 = адреса рядка
    mov eax, [r8]
    add eax, [r8 + 4]
    add eax, [r8 + 8]
    add eax, [r8 + 12]
    ret
outside:
    mov rax, 0
    ret
calc ENDP

END
