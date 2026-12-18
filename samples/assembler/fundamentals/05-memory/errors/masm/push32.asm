; помилка асемблера: 32-бітного push у 64-бітному режимі немає
.code

calc PROC
    push eax
    pop eax
    ret
calc ENDP

END
