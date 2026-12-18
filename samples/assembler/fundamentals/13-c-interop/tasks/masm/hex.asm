; calc(a, b, c): друкує a і b шістнадцятковими, повертає c
includelib legacy_stdio_definitions.lib
EXTERN printf:PROC

.data
fmt BYTE "a = 0x%llX, b = 0x%llX", 10, 0

.code

calc PROC
    push rbx
    sub rsp, 32
    mov rbx, r8                 ; c
    mov r8, rdx                 ; 3-й: b (спершу, поки RDX не змінено)
    mov rdx, rcx                ; 2-й: a
    lea rcx, [fmt]
    call printf
    mov rax, rbx
    add rsp, 32
    pop rbx
    ret
calc ENDP

END
