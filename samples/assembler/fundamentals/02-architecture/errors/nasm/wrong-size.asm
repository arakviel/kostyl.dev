; calc() = delta + year + visits + total: сума змінних різного розміру
default rel

section .data
delta:  db -5
year:   dw 2026
visits: dd 100000
total:  dq 5000000000

section .text
global calc

calc:
    movsx rax, byte [delta]     ; rax = -5
    mov rdx, [year]             ; читає 8 байтів, а year займає 2
    add rax, rdx
    movsxd rdx, dword [visits]  ; rdx = 100000
    add rax, rdx
    add rax, [total]            ; 8 байтів додаються без розширення
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
