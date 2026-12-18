; calc(день, місяць, рік) = дата у 16 бітах (формат FAT)
section .text
global calc

calc:
    mov rax, rdx
    sub rax, 1980           ; рік від 1980
    shl rax, 4              ; місце для місяця
    or rax, rsi
    shl rax, 5              ; місце для дня
    or rax, rdi
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
