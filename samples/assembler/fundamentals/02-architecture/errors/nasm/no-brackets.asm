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
    movsx rdx, word [year]      ; rdx = 2026
    add rax, rdx
    movsxd rdx, dword [visits]  ; rdx = 100000
    add rax, rdx
    mov rax, total              ; помилка: без дужок це адреса змінної
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
