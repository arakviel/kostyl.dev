; calc() = розмір щільної структури * 1000 + розмір вирівняної
Dense STRUCT                        ; без вирівнювання: поля впритул
    letter  BYTE  ?
    age     DWORD ?
    points  QWORD ?
    year    WORD  ?
Dense ENDS

Student STRUCT 8
    letter  BYTE  ?
    age     DWORD ?
    points  QWORD ?
    year    WORD  ?
Student ENDS

.code

calc PROC
    mov rax, SIZEOF Dense
    imul rax, rax, 1000
    add rax, SIZEOF Student
    ret
calc ENDP

END
