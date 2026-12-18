; calc(items, count): розвертає масив long long на місці
section .text
global calc

calc:
    mov r8, 0                       ; лівий номер
    mov r9, rsi
    dec r9                          ; правий номер
.check:
    cmp r8, r9
    jge .finish                     ; номери зустрілися
    mov r10, [rdi + r8*8]
    mov r11, [rdi + r9*8]
    mov [rdi + r8*8], r11
    mov [rdi + r9*8], r10
    inc r8
    dec r9
    jmp .check
.finish:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
