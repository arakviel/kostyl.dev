; calc(first, second, count) = номер першого різного байта або -1
.code

calc PROC
    mov r10, rsi
    mov r11, rdi
    mov rsi, rcx                    ; перший блок
    mov rdi, rdx                    ; другий блок
    mov r9, rcx                     ; початок першого
    mov rcx, r8                     ; скільки байтів
    test rcx, rcx
    jz same
    cld
    repe cmpsb                      ; поки [rsi] == [rdi] та rcx != 0
    je same                         ; остання пара теж рівна
    mov rax, rsi
    sub rax, r9
    dec rax                         ; rsi вже за різним байтом
    jmp finish
same:
    mov rax, -1
finish:
    mov rsi, r10
    mov rdi, r11
    ret
calc ENDP

END
