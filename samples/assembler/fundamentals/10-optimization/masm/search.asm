; лінійний і двійковий пошук у відсортованому масиві
.code

linear PROC
    xor eax, eax                    ; номер
next:
    cmp rax, rdx
    jae missing
    cmp [rcx+rax*8], r8
    je done
    inc rax
    jmp next
missing:
    mov rax, -1
done:
    ret
linear ENDP

binary PROC
    xor eax, eax                    ; ліва межа відрізка
halve:
    cmp rdx, 1                      ; rdx - довжина відрізка
    jbe check
    mov r9, rdx
    shr r9, 1                       ; половина довжини
    lea r10, [rax+r9]               ; середина
    cmp [rcx+r10*8], r8
    cmovle rax, r10                 ; ключ не лівіше середини
    sub rdx, r9
    jmp halve
check:
    cmp [rcx+rax*8], r8
    je found
    mov rax, -1
found:
    ret
binary ENDP

END
