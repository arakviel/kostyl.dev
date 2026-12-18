; calc(text, length, symbol) = номер першого символу symbol у тексті або -1
section .text
global calc

calc:
    mov r9, rdi                     ; початок тексту
    mov al, dl                      ; що шукати
    mov rcx, rsi                    ; скільки байтів
    test rcx, rcx
    jz .missing                     ; порожній текст
    cld
    repne scasb                     ; поки [rdi] != al та rcx != 0
    jne .missing                    ; дійшли до кінця без збігу
    mov rax, rdi
    sub rax, r9
    dec rax                         ; rdi вже за знайденим байтом
    ret
.missing:
    mov rax, -1
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
