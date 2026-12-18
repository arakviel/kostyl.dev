; calc(s) = s->age + s->points + s->year; у s->letter записати 'B'
Student STRUCT 8                    ; поля вирівнювати, як у C++
    letter  BYTE  ?
    age     DWORD ?
    points  QWORD ?
    year    WORD  ?
Student ENDS

.code

calc PROC
    movsxd rax, [rcx].Student.age       ; age, зміщення 4
    add rax, [rcx].Student.points       ; points, зміщення 8
    movsx rdx, [rcx].Student.year       ; year, зміщення 16
    add rax, rdx
    mov [rcx].Student.letter, 'B'       ; letter, зміщення 0
    ret
calc ENDP

END
