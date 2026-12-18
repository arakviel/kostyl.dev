; ділення всередині циклу і до циклу
.code

slow PROC
    mov r10, rdx                    ; кількість (rdx потрібен для div)
    xor r11d, r11d                  ; сума
again:
    mov rax, r8                     ; total
    xor edx, edx
    div r9                          ; rax = total / parts, щоразу те саме
    imul rax, [rcx]
    add r11, rax
    add rcx, 8
    dec r10
    jnz again
    mov rax, r11
    ret
slow ENDP

fast PROC
    mov r10, rdx                    ; кількість
    xor r11d, r11d                  ; сума
    mov rax, r8
    xor edx, edx
    div r9
    mov r8, rax                     ; k = total / parts, один раз
next:
    mov rax, [rcx]
    imul rax, r8
    add r11, rax
    add rcx, 8
    dec r10
    jnz next
    mov rax, r11
    ret
fast ENDP

END
