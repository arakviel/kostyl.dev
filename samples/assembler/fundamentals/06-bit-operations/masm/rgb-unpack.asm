; calc(колір) = R*1000000 + G*1000 + B
.code

calc PROC
    mov rax, rcx            ; rax = 0x00RRGGBB
    mov r9, rax
    shr r9, 16              ; R опинився в молодшому байті
    and r9, 0FFh
    mov r10, rax
    shr r10, 8              ; G опинився в молодшому байті
    and r10, 0FFh           ; прибрати R, що лишився вище
    and rax, 0FFh           ; B уже внизу
    imul r9, r9, 1000000
    imul r10, r10, 1000
    add rax, r9
    add rax, r10
    ret
calc ENDP

END
