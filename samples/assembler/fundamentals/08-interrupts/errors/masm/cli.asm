; помилка: cli у звичайній програмі
.code

calc PROC
    cli                             ; заборонити переривання: право лише в ядра
    mov rax, rcx
    ret
calc ENDP

END
