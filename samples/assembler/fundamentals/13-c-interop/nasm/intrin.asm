; ті самі три операції, що в intrin.cpp, окремими функціями
section .text
global add4_asm
global bswap_asm
global mulhi_asm

add4_asm:                       ; RDI = a, RSI = b, RDX = r
    movdqu xmm0, [rdi]
    movdqu xmm1, [rsi]
    paddd xmm0, xmm1
    movdqu [rdx], xmm0
    ret

bswap_asm:                      ; RDI = x
    mov rax, rdi
    bswap rax
    ret

mulhi_asm:                      ; RDI = a, RSI = b
    mov rax, rdi
    mul rsi                     ; RDX:RAX = a * b
    mov rax, rdx
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
