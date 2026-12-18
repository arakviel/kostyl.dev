; сума масиву long long по два елементи (SSE2)
.code

calc PROC
    pxor xmm0, xmm0                 ; дві суми
    xor r8d, r8d                    ; номер
    mov r9, rdx
    and r9, -2
    jmp check2
two:
    movdqu xmm1, xmmword ptr [rcx+r8*8]
    paddq xmm0, xmm1
    add r8, 2
check2:
    cmp r8, r9
    jb two
    pshufd xmm1, xmm0, 4Eh          ; старше qword на місце молодшого
    paddq xmm0, xmm1
    movq rax, xmm0
    cmp r8, rdx
    jae done
    add rax, [rcx+r8*8]             ; непарний останній елемент
done:
    ret
calc ENDP

END
