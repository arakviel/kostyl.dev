; calc() = numbers[1] + numbers[3]
.data
numbers     DWORD 10, 20, 30, 40

.code

calc PROC
    mov eax, [numbers + 4]          ; другий елемент: зміщення 4 байти
    add eax, [numbers + 12]         ; четвертий елемент: зміщення 12 байтів
    ret
calc ENDP

END
