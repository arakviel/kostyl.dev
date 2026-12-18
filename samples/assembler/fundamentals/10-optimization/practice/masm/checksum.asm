; XOR усіх елементів, розгортання в чотири рази
.code

calc PROC
    xor eax, eax
    xor r8d, r8d                    ; номер
    mov r9, rdx
    and r9, -4
    jmp check4
four:
    xor rax, [rcx+r8*8]
    xor rax, [rcx+r8*8+8]
    xor rax, [rcx+r8*8+16]
    xor rax, [rcx+r8*8+24]
    add r8, 4
check4:
    cmp r8, r9
    jb four
    jmp check1
one:
    xor rax, [rcx+r8*8]
    inc r8
check1:
    cmp r8, rdx
    jb one
    ret
calc ENDP

END
