; сума масиву int: по одному, SSE2 (по 4), AVX2 (по 8); cpuid
.code

sum_scalar PROC
    xor eax, eax
    xor r8d, r8d
again:
    add eax, [rcx+r8*4]
    inc r8
    cmp r8, rdx
    jb again
    ret
sum_scalar ENDP

sum_sse PROC
    pxor xmm0, xmm0                 ; чотири суми = 0
    xor r10d, r10d                  ; номер
    mov r9, rdx
    and r9, -4                      ; кількість у повних четвірках
    jmp check4
four:
    movdqu xmm1, xmmword ptr [rcx+r10*4]
    paddd xmm0, xmm1                ; чотири додавання однією інструкцією
    add r10, 4
check4:
    cmp r10, r9
    jb four
    movdqu xmmword ptr [r8], xmm0   ; показати чотири суми в C++
    pshufd xmm1, xmm0, 4Eh          ; поміняти половини місцями
    paddd xmm0, xmm1
    pshufd xmm1, xmm0, 0B1h         ; поміняти сусідні елементи
    paddd xmm0, xmm1
    movd eax, xmm0                  ; сума в молодшому елементі
    jmp check1
one:
    add eax, [rcx+r10*4]            ; залишок
    inc r10
check1:
    cmp r10, rdx
    jb one
    ret
sum_sse ENDP

sum_avx2 PROC
    vpxor xmm0, xmm0, xmm0          ; вісім сум = 0 (очищає весь ymm0)
    xor r10d, r10d
    mov r9, rdx
    and r9, -8                      ; кількість у повних вісімках
    jmp check8
eight:
    vpaddd ymm0, ymm0, ymmword ptr [rcx+r10*4]
    add r10, 8
check8:
    cmp r10, r9
    jb eight
    vmovdqu ymmword ptr [r8], ymm0  ; показати вісім сум
    vextracti128 xmm1, ymm0, 1      ; старша половина ymm0
    vpaddd xmm0, xmm0, xmm1         ; тепер чотири суми
    vpshufd xmm1, xmm0, 4Eh
    vpaddd xmm0, xmm0, xmm1
    vpshufd xmm1, xmm0, 0B1h
    vpaddd xmm0, xmm0, xmm1
    vmovd eax, xmm0
    vzeroupper                      ; обнулити старші половини ymm
    jmp check1
one:
    add eax, [rcx+r10*4]
    inc r10
check1:
    cmp r10, rdx
    jb one
    ret
sum_avx2 ENDP

has_avx2 PROC
    push rbx                        ; cpuid псує rbx
    xor eax, eax
    cpuid                           ; eax = найбільший номер функції
    cmp eax, 7
    jb absent
    mov eax, 1
    cpuid
    and ecx, 18000000h              ; біти 27 (OSXSAVE) і 28 (AVX)
    cmp ecx, 18000000h
    jne absent
    xor ecx, ecx
    xgetbv                          ; що зберігає операційна система
    and eax, 6                      ; біти 1 (XMM) і 2 (YMM)
    cmp eax, 6
    jne absent
    mov eax, 7
    xor ecx, ecx
    cpuid
    mov eax, ebx
    shr eax, 5                      ; біт 5 - AVX2
    and eax, 1
    pop rbx
    ret
absent:
    xor eax, eax
    pop rbx
    ret
has_avx2 ENDP

cpu_name PROC
    push rbx
    mov r8, rcx                     ; cpuid перезаписує rcx
    mov r9d, 80000002h
part:
    mov eax, r9d
    cpuid                           ; 16 символів назви
    mov [r8], eax
    mov [r8+4], ebx
    mov [r8+8], ecx
    mov [r8+12], edx
    add r8, 16
    inc r9d
    cmp r9d, 80000004h
    jbe part
    mov byte ptr [r8], 0
    pop rbx
    ret
cpu_name ENDP

END
