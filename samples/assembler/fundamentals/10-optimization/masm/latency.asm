; чотири множення в ланцюжку і чотири незалежні
.code

chained PROC
    mov eax, 1
    mov r9d, 1
    mov r10d, 1
    mov r11d, 1
    mov r8d, 3                      ; множник
again:
    imul rax, r8
    imul rax, r8
    imul rax, r8
    imul rax, r8
    dec rcx
    jnz again
    imul rax, r9                    ; зібрати добуток в один регістр
    imul rax, r10
    imul rax, r11
    ret
chained ENDP

independent PROC
    mov eax, 1
    mov r9d, 1
    mov r10d, 1
    mov r11d, 1
    mov r8d, 3                      ; множник
next:
    imul rax, r8
    imul r9, r8
    imul r10, r8
    imul r11, r8
    dec rcx
    jnz next
    imul rax, r9                    ; зібрати добуток в один регістр
    imul rax, r10
    imul rax, r11
    ret
independent ENDP

END
