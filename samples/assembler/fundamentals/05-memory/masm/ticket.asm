; calc(age): ціна квитка — до 6 років 0, від 65 років 40, решта 100
.code

calc PROC
    cmp rcx, 6
    jl child                ; age < 6
    cmp rcx, 65
    jge senior              ; age >= 65
    mov rax, 100            ; жодна умова не спрацювала
    ret
child:
    mov rax, 0
    ret
senior:
    mov rax, 40
    ret
calc ENDP

END
