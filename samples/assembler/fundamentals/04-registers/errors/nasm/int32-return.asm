; результат у eax без розширення знаку
section .text
global calc

calc:
    mov eax, edi            ; eax = a
    sub eax, esi            ; eax = a - b, старші біти rax = 0
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
