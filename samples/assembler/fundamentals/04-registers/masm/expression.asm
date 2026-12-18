; calc(a, b, c) = (a*b + c) / (a - b); якщо a = b, повертає 0
.code

calc PROC
    mov rax, rcx            ; rax = a
    imul rax, rdx           ; rax = a*b
    add rax, r8             ; rax = a*b + c
    mov r9, rcx
    sub r9, rdx             ; r9 = a - b
    cmp r9, 0
    je div_zero
    cqo                     ; rdx:rax = чисельник; b у rdx більше не потрібне
    idiv r9
    ret
div_zero:
    mov rax, 0
    ret
calc ENDP

END
