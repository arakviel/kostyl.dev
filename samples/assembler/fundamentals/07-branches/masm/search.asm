; calc(text, length, symbol) = номер першого символу symbol у тексті або -1
.code

calc PROC
    mov r10, rdi
    mov rdi, rcx                    ; де шукати
    mov r9, rcx                     ; початок тексту
    mov al, r8b                     ; що шукати
    mov rcx, rdx                    ; скільки байтів
    test rcx, rcx
    jz missing                      ; порожній текст
    cld
    repne scasb                     ; поки [rdi] != al та rcx != 0
    jne missing                     ; дійшли до кінця без збігу
    mov rax, rdi
    sub rax, r9
    dec rax                         ; rdi вже за знайденим байтом
    jmp finish
missing:
    mov rax, -1
finish:
    mov rdi, r10
    ret
calc ENDP

END
