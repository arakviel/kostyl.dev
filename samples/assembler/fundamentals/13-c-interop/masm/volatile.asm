; навмисна помилка: значення a тримають у R10 під час виклику printf
includelib legacy_stdio_definitions.lib
EXTERN printf:PROC

.data
fmt BYTE "a = %lld", 10, 0

.code

calc PROC
    sub rsp, 40
    mov r10, rcx                ; R10 має право змінити будь-яка функція
    mov rdx, rcx
    lea rcx, [fmt]
    call printf
    mov rax, r10                ; що лишилося в R10?
    add rsp, 40
    ret
calc ENDP

END
