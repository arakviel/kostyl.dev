; помилка build: ім'я масиву разом з індексним регістром
.data
numbers     DWORD 10, 20, 30, 40, 50, 60, 70, 80

.code

calc PROC
    mov eax, [numbers + rcx*4]      ; абсолютна 32-бітна адреса
    ret
calc ENDP

END
