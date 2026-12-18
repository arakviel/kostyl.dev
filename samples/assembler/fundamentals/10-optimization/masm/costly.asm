; div проти множення, loop проти dec і jnz
.code

tenth_div PROC
    mov r10, rdx                    ; кількість
    xor r9d, r9d                    ; сума
    mov r8d, 10
again:
    mov rax, [rcx]
    xor edx, edx
    div r8                          ; rax = x / 10
    add r9, rax
    add rcx, 8
    dec r10
    jnz again
    mov rax, r9
    ret
tenth_div ENDP

tenth_mul PROC
    mov r10, rdx                    ; кількість
    xor r9d, r9d                    ; сума
    mov r8, 0CCCCCCCCCCCCCCCDh      ; (2^67 + 2) / 10
next:
    mov rax, [rcx]
    mul r8                          ; rdx:rax = x * r8
    shr rdx, 3                      ; rdx = x / 10
    add r9, rdx
    add rcx, 8
    dec r10
    jnz next
    mov rax, r9
    ret
tenth_mul ENDP

spin_loop PROC
back:
    loop back
    ret
spin_loop ENDP

spin_dec PROC
down:
    dec rcx
    jnz down
    ret
spin_dec ENDP

END
