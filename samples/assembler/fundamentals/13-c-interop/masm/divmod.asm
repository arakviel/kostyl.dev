; DivResult calc(a, b): 16 байтів результату пишуть за прихованою адресою
.code

calc PROC                       ; RCX = адреса результату, RDX = a, R8 = b
    mov rax, rdx
    cqo
    idiv r8
    mov [rcx], rax              ; quot
    mov [rcx+8], rdx            ; rem
    mov rax, rcx                ; повернути ту саму адресу
    ret
calc ENDP

END
