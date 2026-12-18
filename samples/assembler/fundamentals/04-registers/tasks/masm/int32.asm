; calc(a, b, c) = (a + b) * c / 10 у 32-бітних регістрах
.code

calc PROC
    mov eax, ecx            ; eax = a
    add eax, edx            ; eax = a + b
    imul eax, r8d           ; eax = (a + b) * c
    cdq                     ; edx:eax = eax зі знаком
    mov r9d, 10
    idiv r9d                ; eax = частка
    movsxd rax, eax         ; результат функції має 64 біти
    ret
calc ENDP

END
