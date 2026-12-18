; volatile.asm без помилки: a лежить у RBX і переживає printf
includelib legacy_stdio_definitions.lib
EXTERN printf:PROC

.data
fmt BYTE "a = %lld", 10, 0

.code

calc PROC
    push rbx                    ; старе значення RBX належить тому, хто викликав
    sub rsp, 32
    mov rbx, rcx
    mov rdx, rcx
    lea rcx, [fmt]
    call printf
    mov rax, rbx
    add rsp, 32
    pop rbx
    ret
calc ENDP

END
