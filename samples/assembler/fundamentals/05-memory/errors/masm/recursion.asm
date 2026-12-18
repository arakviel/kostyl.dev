; помилка під час запуску: процедура викликає себе без кінця
.code

calc PROC
    call calc
    ret
calc ENDP

END
