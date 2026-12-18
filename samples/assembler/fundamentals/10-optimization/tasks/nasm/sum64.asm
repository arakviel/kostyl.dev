; сума масиву long long по два елементи (SSE2)
default rel
section .text
global calc

calc:
    pxor xmm0, xmm0                 ; дві суми
    xor r8d, r8d                    ; номер
    mov r9, rsi
    and r9, -2
    jmp .check2
.two:
    movdqu xmm1, [rdi+r8*8]
    paddq xmm0, xmm1
    add r8, 2
.check2:
    cmp r8, r9
    jb .two
    pshufd xmm1, xmm0, 0x4E         ; старше qword на місце молодшого
    paddq xmm0, xmm1
    movq rax, xmm0
    cmp r8, rsi
    jae .done
    add rax, [rdi+r8*8]             ; непарний останній елемент
.done:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
