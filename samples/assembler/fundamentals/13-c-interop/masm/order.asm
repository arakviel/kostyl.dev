; printf, потім WriteFile: у якому порядку з'являться рядки?
includelib legacy_stdio_definitions.lib
EXTERN printf:PROC
EXTERN GetStdHandle:PROC
EXTERN WriteFile:PROC

.data
first       BYTE "first: printf", 10, 0
second      BYTE "second: WriteFile", 10
SECOND_LEN  EQU $ - second

.code

calc PROC
    sub rsp, 56
    lea rcx, [first]
    call printf                     ; текст потрапляє в буфер бібліотеки C
    mov ecx, -11                    ; STD_OUTPUT_HANDLE
    call GetStdHandle
    mov rcx, rax
    lea rdx, [second]
    mov r8d, SECOND_LEN
    lea r9, [rsp+40]
    mov QWORD PTR [rsp+32], 0
    call WriteFile                  ; текст іде в ОС одразу
    xor eax, eax
    add rsp, 56
    ret
calc ENDP

END
