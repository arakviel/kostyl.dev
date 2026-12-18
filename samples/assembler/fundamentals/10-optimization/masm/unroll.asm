; сума масиву: звичайний цикл, розгорнутий, із чотирма сумами
.code

sum_plain PROC
    xor eax, eax                    ; сума
    xor r8d, r8d                    ; номер
again:
    add rax, [rcx+r8*8]
    inc r8
    cmp r8, rdx
    jb again
    ret
sum_plain ENDP

sum_unrolled PROC
    xor eax, eax                    ; сума
    xor r8d, r8d                    ; номер
four:
    add rax, [rcx+r8*8]
    add rax, [rcx+r8*8+8]
    add rax, [rcx+r8*8+16]
    add rax, [rcx+r8*8+24]
    add r8, 4
    cmp r8, rdx
    jb four                         ; лише для кількості, кратної 4
    ret
sum_unrolled ENDP

sum_four PROC
    xor eax, eax                    ; чотири суми
    xor r9d, r9d
    xor r10d, r10d
    xor r11d, r11d
    xor r8d, r8d                    ; номер
quad:
    add rax, [rcx+r8*8]
    add r9, [rcx+r8*8+8]
    add r10, [rcx+r8*8+16]
    add r11, [rcx+r8*8+24]
    add r8, 4
    cmp r8, rdx
    jb quad
    add rax, r9
    add r10, r11
    add rax, r10
    ret
sum_four ENDP

END
