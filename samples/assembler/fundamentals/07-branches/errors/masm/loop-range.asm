; тіло циклу довше, ніж дістає loop
.code

calc PROC
    mov rax, 0
    mov rcx, 3
body:
    REPEAT 50
        add rax, 1000000            ; 6 байтів, разом 300
    ENDM
    loop body                       ; помилка: loop переходить не далі 128 байтів
    ret
calc ENDP

END
