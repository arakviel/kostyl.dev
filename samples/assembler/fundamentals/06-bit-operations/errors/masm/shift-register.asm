; кількість позицій у rdx
.code

calc PROC
    mov rax, rcx
    shl rax, rdx            ; помилка: дозволені лише число або cl
    ret
calc ENDP

END
