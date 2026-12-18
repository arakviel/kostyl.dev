; c[i] = a[i] + b[i] векторами SSE2
.code

calc PROC
    xor r10d, r10d                  ; номер
    mov r11, r9                     ; r9 - кількість
    and r11, -4
    jmp check4
four:
    movdqu xmm0, xmmword ptr [rcx+r10*4]
    movdqu xmm1, xmmword ptr [rdx+r10*4]
    paddd xmm0, xmm1
    movdqu xmmword ptr [r8+r10*4], xmm0
    add r10, 4
check4:
    cmp r10, r11
    jb four
    jmp check1
one:
    mov eax, [rcx+r10*4]
    add eax, [rdx+r10*4]
    mov [r8+r10*4], eax
    inc r10
check1:
    cmp r10, r9
    jb one
    ret
calc ENDP

END
