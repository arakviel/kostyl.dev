; calc(a, b, c): друкує рядок через Windows API, повертає кількість записаних байтів
EXTERN GetStdHandle:PROC
EXTERN WriteFile:PROC

.data
message     BYTE "hello from asm", 10
MESSAGE_LEN EQU $ - message

.code

calc PROC
    sub rsp, 56                     ; тіньовий простір, 5-й параметр, змінна written
    mov ecx, -11                    ; STD_OUTPUT_HANDLE
    call GetStdHandle               ; rax = дескриптор (handle) виводу
    mov rcx, rax                    ; 1: куди писати
    lea rdx, [message]              ; 2: адреса тексту
    mov r8d, MESSAGE_LEN            ; 3: скільки байтів
    lea r9, [rsp+40]                ; 4: куди записати, скільки вийшло
    mov QWORD PTR [rsp+32], 0       ; 5: NULL, передається через стек
    call WriteFile
    mov eax, DWORD PTR [rsp+40]     ; результат calc: кількість байтів
    add rsp, 56
    ret
calc ENDP

END
