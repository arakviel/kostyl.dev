; результат у eax без розширення знаку
.code

calc PROC
    mov eax, ecx            ; eax = a
    sub eax, edx            ; eax = a - b, старші біти rax = 0
    ret
calc ENDP

END
