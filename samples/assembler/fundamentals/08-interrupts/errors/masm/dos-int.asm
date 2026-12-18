; помилка: переривання DOS у 64-бітній програмі
.data
message     BYTE "hello$"

.code

calc PROC
    lea rdx, [message]
    mov ah, 9                       ; DOS: вивести рядок
    int 21h
    mov rax, rcx
    ret
calc ENDP

END
