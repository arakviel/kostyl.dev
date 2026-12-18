; calc(a, b, c) = (a + b) * (a - c), проміжні значення у власному тіньовому просторі
.code

calc PROC
    mov rax, rcx
    add rax, rdx
    mov [rsp+8], rax            ; sum: місце, яке відвів той, хто викликав
    mov rax, rcx
    sub rax, r8
    mov [rsp+16], rax           ; diff
    mov rax, [rsp+8]
    imul rax, [rsp+16]
    ret
calc ENDP

END
