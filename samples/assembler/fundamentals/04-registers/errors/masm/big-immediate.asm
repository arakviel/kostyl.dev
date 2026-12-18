; число не вміщується в 32 біти
.code

calc PROC
    mov rax, rcx
    add rax, 5000000000     ; помилка: константа add має лише 32 біти
    ret
calc ENDP

END
