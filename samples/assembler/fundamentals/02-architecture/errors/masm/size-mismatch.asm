; calc() = delta + year + visits + total: сума змінних різного розміру
.data
delta   BYTE  -5
year    WORD  2026
visits  DWORD 100000
total   QWORD 5000000000

.code

calc PROC
    movsx rax, delta            ; rax = -5
    mov rdx, year               ; помилка: 8 байтів із 2-байтової змінної
    add rax, rdx
    movsxd rdx, visits          ; rdx = 100000
    add rax, rdx
    add rax, total              ; 8 байтів додаються без розширення
    ret
calc ENDP

END
