; ділення всередині циклу і до циклу
default rel
section .text
global slow, fast

slow:
    mov r8, rdx                     ; total (rdx потрібен для div)
    xor r11d, r11d                  ; сума
.again:
    mov rax, r8
    xor edx, edx
    div rcx                         ; rax = total / parts, щоразу те саме
    imul rax, [rdi]
    add r11, rax
    add rdi, 8
    dec rsi
    jnz .again
    mov rax, r11
    ret

fast:
    xor r11d, r11d                  ; сума
    mov rax, rdx
    xor edx, edx
    div rcx
    mov r8, rax                     ; k = total / parts, один раз
.next:
    mov rax, [rdi]
    imul rax, r8
    add r11, rax
    add rdi, 8
    dec rsi
    jnz .next
    mov rax, r11
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
