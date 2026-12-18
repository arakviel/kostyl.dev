; подвоює кожен елемент масиву: RCX = адреса, RDX = кількість
.code

twice PROC
    xor r8, r8                  ; індекс
next:
    cmp r8, rdx
    jg done                     ; помилка: має бути jge
    mov rax, [rcx+r8*8]
    add rax, rax
    mov [rcx+r8*8], rax
    inc r8
    jmp next
done:
    ret
twice ENDP

END
