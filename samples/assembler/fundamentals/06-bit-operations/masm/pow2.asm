; calc(a, r): a shl 3, a shr 1, a sar 1, a idiv 2
.code

calc PROC
    mov r8, rdx             ; адреса r: idiv зітре rdx
    mov rax, rcx
    shl rax, 3              ; a * 8
    mov [r8], rax
    mov rax, rcx
    shr rax, 1              ; a / 2 без знака
    mov [r8+8], rax
    mov rax, rcx
    sar rax, 1              ; a / 2 зі знаком, округлення вниз
    mov [r8+16], rax
    mov rax, rcx
    cqo
    mov r9, 2
    idiv r9                 ; a / 2, округлення до нуля
    mov [r8+24], rax
    ret
calc ENDP

END
