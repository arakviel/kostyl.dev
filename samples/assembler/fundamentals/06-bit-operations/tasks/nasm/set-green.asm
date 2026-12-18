; calc(колір, g) = той самий колір із новою складовою G
section .text
global calc

calc:
    mov rax, rdi            ; 0x00RRGGBB
    and rax, ~0xFF00        ; очистити поле G
    mov r9, rsi
    shl r9, 8               ; поставити нове G на його місце
    or rax, r9
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
