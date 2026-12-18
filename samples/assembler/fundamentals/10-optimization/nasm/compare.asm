; сума int: SSE2 із чотирма регістрами-накопичувачами (16 чисел за ітерацію)
default rel
section .text
global hand_sum

hand_sum:
    pxor xmm0, xmm0
    pxor xmm1, xmm1
    pxor xmm2, xmm2
    pxor xmm3, xmm3
    xor r8d, r8d
    mov r9, rsi
    and r9, -16
    jmp .check16
.sixteen:
    movdqu xmm4, [rdi+r8*4]
    paddd xmm0, xmm4
    movdqu xmm5, [rdi+r8*4+16]
    paddd xmm1, xmm5
    movdqu xmm4, [rdi+r8*4+32]
    paddd xmm2, xmm4
    movdqu xmm5, [rdi+r8*4+48]
    paddd xmm3, xmm5
    add r8, 16
.check16:
    cmp r8, r9
    jb .sixteen
    paddd xmm0, xmm1
    paddd xmm2, xmm3
    paddd xmm0, xmm2
    pshufd xmm1, xmm0, 0x4E
    paddd xmm0, xmm1
    pshufd xmm1, xmm0, 0xB1
    paddd xmm0, xmm1
    movd eax, xmm0
    jmp .check1
.one:
    add eax, [rdi+r8*4]
    inc r8
.check1:
    cmp r8, rsi
    jb .one
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
