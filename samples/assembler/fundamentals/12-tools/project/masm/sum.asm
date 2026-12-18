; сума масиву: RCX = адреса, RDX = кількість
.code

array_sum PROC
    xor rax, rax
    xor r8, r8
next:
    cmp r8, rdx
    jge done
    add rax, [rcx+r8*8]
    inc r8
    jmp next
done:
    ret
array_sum ENDP

END
