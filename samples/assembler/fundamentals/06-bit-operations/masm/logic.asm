; calc(a, b, r): a and b, a or b, a xor b, not a
.code

calc PROC
    mov rax, rcx
    and rax, rdx            ; 1 лише там, де 1 в обох
    mov [r8], rax
    mov rax, rcx
    or rax, rdx             ; 1 там, де 1 хоч в одному
    mov [r8+8], rax
    mov rax, rcx
    xor rax, rdx            ; 1 там, де біти різні
    mov [r8+16], rax
    mov rax, rcx
    not rax                 ; усі біти навпаки
    mov [r8+24], rax
    ret
calc ENDP

END
