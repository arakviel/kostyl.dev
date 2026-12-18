; a*10 + b/8 + c%16 без mul і div
.code

calc PROC
    lea rax, [rcx+rcx*4]            ; a * 5
    add rax, rax                    ; a * 10
    shr rdx, 3                      ; b / 8 без знака
    add rax, rdx
    and r8d, 15                     ; c % 16 без знака
    add rax, r8
    ret
calc ENDP

END
