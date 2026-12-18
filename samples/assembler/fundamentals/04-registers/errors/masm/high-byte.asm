; AH разом із регістром R8B
.code

calc PROC
    mov ah, r8b             ; помилка: AH не поєднується з R8B
    ret
calc ENDP

END
