; c[i] = a[i] + b[i] векторами SSE2
default rel
section .text
global calc

calc:
    xor r10d, r10d                  ; номер
    mov r11, rcx                    ; rcx - кількість
    and r11, -4
    jmp .check4
.four:
    movdqu xmm0, [rdi+r10*4]
    movdqu xmm1, [rsi+r10*4]
    paddd xmm0, xmm1
    movdqu [rdx+r10*4], xmm0
    add r10, 4
.check4:
    cmp r10, r11
    jb .four
    jmp .check1
.one:
    mov eax, [rdi+r10*4]
    add eax, [rsi+r10*4]
    mov [rdx+r10*4], eax
    inc r10
.check1:
    cmp r10, rcx
    jb .one
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
