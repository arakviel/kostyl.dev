; помилка асемблера: такого масштабу немає
.code

calc PROC
    lea rax, [rcx + rdx*3]
    ret
calc ENDP

END
