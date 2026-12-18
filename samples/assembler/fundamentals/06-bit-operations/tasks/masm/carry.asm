; calc(a, b) = перенесення під час додавання a + b без знака
.code

calc PROC
    mov rax, rcx
    add rax, rdx            ; CF = перенесення
    mov rax, 0              ; mov не чіпає прапорців
    adc rax, 0              ; rax = CF
    ret
calc ENDP

END
