; завдання на передбачення значень RAX і CF
.code

calc PROC
    mov rax, rcx
    shl al, 1
    sar al, 2
    rol al, 4
    xor al, 0Fh
    ret
calc ENDP

END
