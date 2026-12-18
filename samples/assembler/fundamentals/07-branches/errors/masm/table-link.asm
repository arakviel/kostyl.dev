; адреса таблиці разом з індексом не лінкується
.code

calc PROC
    jmp qword ptr [table + rcx*8]   ; помилка лінкування
one:
    mov rax, 1
    ret

table QWORD one
calc ENDP

END
