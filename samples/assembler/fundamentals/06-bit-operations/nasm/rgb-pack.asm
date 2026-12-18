; calc(r, g, b) = колір 0x00RRGGBB; r, g, b від 0 до 255
section .text
global calc

calc:
    mov rax, rdi            ; 0000RR
    shl rax, 8              ; 00RR00
    or rax, rsi             ; 00RRGG
    shl rax, 8              ; RRGG00
    or rax, rdx             ; RRGGBB
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
