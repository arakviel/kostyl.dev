; перший елемент + останній + bonus: RCX = адреса, RDX = кількість
.data
bonus QWORD 100

.code
calc PROC
    mov rax, [rcx]              ; перший елемент
    add rax, [rcx+rdx*8-8]      ; останній: адреса + кількість*8 - 8
    add rax, bonus              ; значення змінної
    ret
calc ENDP
END
