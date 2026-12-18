; ті самі три операції, що в intrin.cpp, окремими функціями
.code

add4_asm PROC                   ; RCX = a, RDX = b, R8 = r
    movdqu xmm0, XMMWORD PTR [rcx]
    movdqu xmm1, XMMWORD PTR [rdx]
    paddd xmm0, xmm1
    movdqu XMMWORD PTR [r8], xmm0
    ret
add4_asm ENDP

bswap_asm PROC                  ; RCX = x
    mov rax, rcx
    bswap rax
    ret
bswap_asm ENDP

mulhi_asm PROC                  ; RCX = a, RDX = b
    mov rax, rcx
    mul rdx                     ; RDX:RAX = a * b
    mov rax, rdx
    ret
mulhi_asm ENDP

END
