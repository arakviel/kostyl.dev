; calc(a, b, c): друкує, чи від'ємне a, і повертає кількість записаних байтів
EXTERN GetStdHandle:PROC
EXTERN WriteFile:PROC

.data
negative        BYTE "negative", 10
NEGATIVE_LEN    EQU $ - negative
positive        BYTE "not negative", 10
POSITIVE_LEN    EQU $ - positive

.code

calc PROC
    push rbx
    mov rbx, rcx                    ; a переживе виклик GetStdHandle
    sub rsp, 48
    mov ecx, -11                    ; STD_OUTPUT_HANDLE
    call GetStdHandle
    mov rcx, rax
    lea rdx, [positive]
    mov r8d, POSITIVE_LEN
    cmp rbx, 0
    jge write
    lea rdx, [negative]
    mov r8d, NEGATIVE_LEN
write:
    lea r9, [rsp+40]
    mov QWORD PTR [rsp+32], 0
    call WriteFile
    mov eax, DWORD PTR [rsp+40]
    add rsp, 48
    pop rbx
    ret
calc ENDP

END
