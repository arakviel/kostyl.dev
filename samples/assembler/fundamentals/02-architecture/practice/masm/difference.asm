; calc() = total - visits + delta
.data
delta   BYTE  -5
visits  DWORD 100000
total   QWORD 5000000000

.code

calc PROC
    mov rax, total              ; rax = total
    movsxd rdx, visits          ; rdx = visits
    sub rax, rdx
    movsx rdx, delta            ; rdx = delta зі знаком
    add rax, rdx
    ret
calc ENDP

END
