; calc(unit, n) = секунди: unit 0 - n, 1 - n*60, 2 - n*3600, інше - -1
.code

calc PROC
    cmp rcx, 2
    ja other
    lea rax, table
    jmp qword ptr [rax + rcx*8]
from_seconds:
    mov rax, rdx
    ret
from_minutes:
    imul rax, rdx, 60
    ret
from_hours:
    imul rax, rdx, 3600
    ret
other:
    mov rax, -1
    ret

table QWORD from_seconds, from_minutes, from_hours
calc ENDP

END
