; сума int: SSE2 із чотирма регістрами-накопичувачами (16 чисел за ітерацію)
.code

hand_sum PROC
    pxor xmm0, xmm0
    pxor xmm1, xmm1
    pxor xmm2, xmm2
    pxor xmm3, xmm3
    xor r8d, r8d
    mov r9, rdx
    and r9, -16
    jmp check16
sixteen:
    movdqu xmm4, xmmword ptr [rcx+r8*4]
    paddd xmm0, xmm4
    movdqu xmm5, xmmword ptr [rcx+r8*4+16]
    paddd xmm1, xmm5
    movdqu xmm4, xmmword ptr [rcx+r8*4+32]
    paddd xmm2, xmm4
    movdqu xmm5, xmmword ptr [rcx+r8*4+48]
    paddd xmm3, xmm5
    add r8, 16
check16:
    cmp r8, r9
    jb sixteen
    paddd xmm0, xmm1
    paddd xmm2, xmm3
    paddd xmm0, xmm2
    pshufd xmm1, xmm0, 4Eh
    paddd xmm0, xmm1
    pshufd xmm1, xmm0, 0B1h
    paddd xmm0, xmm1
    movd eax, xmm0
    jmp check1
one:
    add eax, [rcx+r8*4]
    inc r8
check1:
    cmp r8, rdx
    jb one
    ret
hand_sum ENDP

END
