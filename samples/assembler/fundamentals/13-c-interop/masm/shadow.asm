; чотири локальні змінні зі значенням 7 і виклик sum4(1, 2, 3, 4)
EXTERN sum4:PROC

.code

calc PROC
    sub rsp, 72                 ; 32 тіньовий простір + 32 локальні + 8
    mov QWORD PTR [rsp+32], 7   ; локальні лежать НАД тіньовим простором
    mov QWORD PTR [rsp+40], 7
    mov QWORD PTR [rsp+48], 7
    mov QWORD PTR [rsp+56], 7
    mov ecx, 1
    mov edx, 2
    mov r8d, 3
    mov r9d, 4
    call sum4
    imul rax, [rsp+32], 1000    ; скласти чотири локальні в одне число
    imul rdx, [rsp+40], 100
    add rax, rdx
    imul rdx, [rsp+48], 10
    add rax, rdx
    add rax, [rsp+56]
    add rsp, 72
    ret
calc ENDP

broken PROC
    sub rsp, 40                 ; 32 локальні + 8; тіньового простору немає
    mov QWORD PTR [rsp], 7      ; локальні лежать ТАМ, де тіньовий простір
    mov QWORD PTR [rsp+8], 7
    mov QWORD PTR [rsp+16], 7
    mov QWORD PTR [rsp+24], 7
    mov ecx, 1
    mov edx, 2
    mov r8d, 3
    mov r9d, 4
    call sum4                   ; sum4 має право писати в [rsp] ... [rsp+31]
    imul rax, [rsp], 1000
    imul rdx, [rsp+8], 100
    add rax, rdx
    imul rdx, [rsp+16], 10
    add rax, rdx
    add rax, [rsp+24]
    add rsp, 40
    ret
broken ENDP

END
