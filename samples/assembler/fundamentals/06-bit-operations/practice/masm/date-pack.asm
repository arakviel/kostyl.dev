; calc(день, місяць, рік) = дата у 16 бітах (формат FAT)
.code

calc PROC
    mov rax, r8
    sub rax, 1980           ; рік від 1980
    shl rax, 4              ; місце для місяця
    or rax, rdx
    shl rax, 5              ; місце для дня
    or rax, rcx
    ret
calc ENDP

END
