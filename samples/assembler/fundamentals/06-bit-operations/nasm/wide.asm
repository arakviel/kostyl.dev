; 128-бітні числа: calc = a + b, diff = a - b, twice = a * 2
section .text
global calc
global diff
global twice

calc:
    mov rax, [rdi]          ; молодша половина a
    add rax, [rsi]          ; плюс молодша половина b, перенесення в CF
    mov [rdx], rax          ; mov не змінює CF
    mov rax, [rdi+8]        ; старша половина a
    adc rax, [rsi+8]        ; плюс старша половина b і CF
    mov [rdx+8], rax
    ret

diff:
    mov rax, [rdi]
    sub rax, [rsi]          ; молодші половини, позика в CF
    mov [rdx], rax
    mov rax, [rdi+8]
    sbb rax, [rsi+8]        ; старші половини мінус CF
    mov [rdx+8], rax
    ret

twice:
    shl qword [rdi], 1      ; старший біт молодшої половини йде в CF
    rcl qword [rdi+8], 1    ; CF входить у молодший біт старшої
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
