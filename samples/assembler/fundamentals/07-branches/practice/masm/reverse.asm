; calc(items, count): розвертає масив long long на місці
.code

calc PROC
    mov r8, 0                       ; лівий номер
    mov r9, rdx
    dec r9                          ; правий номер
check:
    cmp r8, r9
    jge finish                      ; номери зустрілися
    mov r10, [rcx + r8*8]
    mov r11, [rcx + r9*8]
    mov [rcx + r8*8], r11
    mov [rcx + r9*8], r10
    inc r8
    dec r9
    jmp check
finish:
    ret
calc ENDP

END
