    .text
    .globl calc
calc:
    movq (%rdi), %rax
    movq %rsi, %rcx
    decq %rcx
    subq (%rdi,%rcx,8), %rax
    ret

    .section .note.GNU-stack,"",@progbits
