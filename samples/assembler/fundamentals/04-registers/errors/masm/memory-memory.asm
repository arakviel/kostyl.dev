; обидва операнди в пам'яті
.data
total   QWORD 100
visits  QWORD 7

.code

calc PROC
    mov total, visits       ; помилка: пам'ять — пам'ять
    mov rax, total
    ret
calc ENDP

END
