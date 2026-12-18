; calc(колір) = R*1000000 + G*1000 + B
section .text
global calc

calc:
    mov rax, rdi            ; rax = 0x00RRGGBB
    mov r9, rax
    shr r9, 16              ; R опинився в молодшому байті
    and r9, 0xFF
    mov r10, rax
    shr r10, 8              ; G опинився в молодшому байті
    and r10, 0xFF           ; прибрати R, що лишився вище
    and rax, 0xFF           ; B уже внизу
    imul r9, r9, 1000000
    imul r10, r10, 1000
    add rax, r9
    add rax, r10
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
