; calc(колір, g) = той самий колір із новою складовою G
.code

calc PROC
    mov rax, rcx            ; 0x00RRGGBB
    and rax, NOT 0FF00h     ; очистити поле G
    mov r9, rdx
    shl r9, 8               ; поставити нове G на його місце
    or rax, r9
    ret
calc ENDP

END
