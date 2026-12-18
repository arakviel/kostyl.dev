; calc(): читає два числа функцією scanf і повертає їхню суму, -1 у разі помилки
includelib legacy_stdio_definitions.lib
EXTERN scanf:PROC

.data
fmt BYTE "%lld %lld", 0

.code

calc PROC
    sub rsp, 56                 ; 32 тіньовий, 8 під x, 8 під y, 8 вирівнювання
    lea rcx, [fmt]
    lea rdx, [rsp+32]           ; адреса x
    lea r8, [rsp+40]            ; адреса y
    call scanf
    cmp eax, 2                  ; скільки значень прочитано
    jne failed
    mov rax, [rsp+32]
    add rax, [rsp+40]
    jmp done
failed:
    mov rax, -1
done:
    add rsp, 56
    ret
calc ENDP

END
