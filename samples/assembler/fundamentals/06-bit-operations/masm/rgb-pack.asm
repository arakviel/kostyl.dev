; calc(r, g, b) = колір 0x00RRGGBB; r, g, b від 0 до 255
.code

calc PROC
    mov rax, rcx            ; 0000RR
    shl rax, 8              ; 00RR00
    or rax, rdx             ; 00RRGG
    shl rax, 8              ; RRGG00
    or rax, r8              ; RRGGBB
    ret
calc ENDP

END
