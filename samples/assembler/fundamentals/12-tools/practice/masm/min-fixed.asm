; найменший елемент: RCX = адреса, RDX = кількість
.code

calc PROC
    mov rax, [rcx]
    mov r8, 1
next:
    cmp r8, rdx
    jge done
    cmp [rcx+r8*8], rax
    jge skip                ; знакове порівняння
    mov rax, [rcx+r8*8]
skip:
    inc r8
    jmp next
done:
    ret
calc ENDP
END
