; calc(a, b, c): пише рядок у дескриптор a; у разі помилки повертає мінус код помилки
EXTERN WriteFile:PROC
EXTERN GetLastError:PROC

.data
message     BYTE "text", 10
MESSAGE_LEN EQU $ - message

.code

calc PROC
    sub rsp, 56
    lea rdx, [message]              ; a вже в RCX: це дескриптор
    mov r8d, MESSAGE_LEN
    lea r9, [rsp+40]
    mov QWORD PTR [rsp+32], 0
    call WriteFile
    test eax, eax                   ; 0 означає невдачу
    jz failed
    mov eax, DWORD PTR [rsp+40]
    jmp done
failed:
    call GetLastError               ; eax = код помилки
    neg rax
done:
    add rsp, 56
    ret
calc ENDP

END
