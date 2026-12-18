; calc(text, length) = 1, якщо текст читається однаково з обох боків
.code

calc PROC
    mov r8, 0                       ; лівий номер
    mov r9, rdx
    dec r9                          ; правий номер
check:
    cmp r8, r9
    jge matched                     ; усі пари збіглися
    mov al, [rcx + r8]
    cmp al, [rcx + r9]
    jne differs
    inc r8
    dec r9
    jmp check
matched:
    mov rax, 1
    ret
differs:
    mov rax, 0
    ret
calc ENDP

END
