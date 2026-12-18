; маска з 32 одиниць не вміщується в константу and
.code

calc PROC
    mov rax, 10000000005h   ; біт 40 і число 5
    and rax, 0FFFFFFFFh     ; хотіли лишити молодші 32 біти
    ret
calc ENDP

END
