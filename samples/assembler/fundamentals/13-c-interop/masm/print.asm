; calc(a, b, c) = a + b - c, а також друкує вираз функцією printf
includelib legacy_stdio_definitions.lib
EXTERN printf:PROC

.data
fmt BYTE "%lld + %lld - %lld = %lld", 10, 0

.code

calc PROC
    sub rsp, 56                 ; 32 тіньовий, 8 п'ятий аргумент, 8 локальна, 8 вирівнювання
    mov rax, rcx
    add rax, rdx
    sub rax, r8
    mov [rsp+40], rax           ; зберегти результат: printf змінить RAX
    mov [rsp+32], rax           ; 5-й аргумент: у стеку
    mov r9, r8                  ; 4-й: c
    mov r8, rdx                 ; 3-й: b
    mov rdx, rcx                ; 2-й: a
    lea rcx, [fmt]              ; 1-й: рядок формату
    call printf
    mov rax, [rsp+40]
    add rsp, 56
    ret
calc ENDP

END
