; void* where_am_i()  повертає поточне значення RSP
section .text
global where_am_i

where_am_i:
    mov rax, rsp
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
