; 128-бітні числа: calc = a + b, diff = a - b, twice = a * 2
.code

calc PROC
    mov rax, [rcx]          ; молодша половина a
    add rax, [rdx]          ; плюс молодша половина b, перенесення в CF
    mov [r8], rax           ; mov не змінює CF
    mov rax, [rcx+8]        ; старша половина a
    adc rax, [rdx+8]        ; плюс старша половина b і CF
    mov [r8+8], rax
    ret
calc ENDP

diff PROC
    mov rax, [rcx]
    sub rax, [rdx]          ; молодші половини, позика в CF
    mov [r8], rax
    mov rax, [rcx+8]
    sbb rax, [rdx+8]        ; старші половини мінус CF
    mov [r8+8], rax
    ret
diff ENDP

twice PROC
    shl qword ptr [rcx], 1  ; старший біт молодшої половини йде в CF
    rcl qword ptr [rcx+8], 1 ; CF входить у молодший біт старшої
    ret
twice ENDP

END
