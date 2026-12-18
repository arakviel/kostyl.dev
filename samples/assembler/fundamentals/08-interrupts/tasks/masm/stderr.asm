; calc(a, b, c): пише "warning" у потік помилок і повертає a
EXTERN GetStdHandle:PROC
EXTERN WriteFile:PROC

.data
message     BYTE "warning", 10
MESSAGE_LEN EQU $ - message

.code

calc PROC
    push rbx
    mov rbx, rcx                    ; a: виклики нижче зіпсують RCX
    sub rsp, 48                     ; тіньовий простір, 5-й параметр, written
    mov ecx, -12                    ; STD_ERROR_HANDLE
    call GetStdHandle
    mov rcx, rax
    lea rdx, [message]
    mov r8d, MESSAGE_LEN
    lea r9, [rsp+40]
    mov QWORD PTR [rsp+32], 0
    call WriteFile
    mov rax, rbx
    add rsp, 48
    pop rbx
    ret
calc ENDP

END
