; calc() = total - visits + delta
default rel

section .data
delta:  db -5
visits: dd 100000
total:  dq 5000000000

section .text
global calc

calc:
    mov rax, [total]            ; rax = total
    movsxd rdx, dword [visits]  ; rdx = visits
    sub rax, rdx
    movsx rdx, byte [delta]     ; rdx = delta зі знаком
    add rax, rdx
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
