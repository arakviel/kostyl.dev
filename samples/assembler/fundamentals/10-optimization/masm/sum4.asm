; сума масиву: розгортання в чотири рази з чотирма сумами та залишком
.code

calc PROC
    lea rdx, [rcx+rdx*8]            ; rdx = кінець масиву
    mov r8, rdx
    sub r8, rcx                     ; розмір масиву в байтах
    and r8, -32                     ; лише повні четвірки по 32 байти
    add r8, rcx                     ; r8 = кінець четвірок
    xor eax, eax                    ; чотири суми
    xor r9d, r9d
    xor r10d, r10d
    xor r11d, r11d
    jmp check4
four:
    add rax, [rcx]
    add r9, [rcx+8]
    add r10, [rcx+16]
    add r11, [rcx+24]
    add rcx, 32
check4:
    cmp rcx, r8
    jb four
    add rax, r9                     ; чотири суми в одну
    add r10, r11
    add rax, r10
    jmp check1
one:                                ; залишок: від 0 до 3 елементів
    add rax, [rcx]
    add rcx, 8
check1:
    cmp rcx, rdx
    jb one
    ret
calc ENDP

END
