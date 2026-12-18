; calc(first, second, count) = номер першого різного байта або -1
section .text
global calc

calc:
    mov r9, rsi                     ; початок другого блока
    mov rcx, rdx                    ; скільки байтів; rdi та rsi вже на місці
    test rcx, rcx
    jz .same
    cld
    repe cmpsb                      ; поки [rsi] == [rdi] та rcx != 0
    je .same                        ; остання пара теж рівна
    mov rax, rsi
    sub rax, r9
    dec rax                         ; rsi вже за різним байтом
    ret
.same:
    mov rax, -1
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
