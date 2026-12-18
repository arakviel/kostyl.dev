; два незалежні ланцюжки множень
.code

two_chains PROC
    mov eax, 1
    mov r9d, 1
    mov r10d, 1
    mov r11d, 1
    mov r8d, 3                      ; множник
again:
    imul rax, r8
    imul r9, r8
    imul rax, r8
    imul r9, r8
    dec rcx
    jnz again
    imul rax, r9                    ; зібрати добуток в один регістр
    imul rax, r10
    imul rax, r11
    ret
two_chains ENDP

END
