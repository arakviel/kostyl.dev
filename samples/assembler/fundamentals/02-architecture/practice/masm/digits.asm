; calc(a, b, c): сума двох цифр, заданих їхніми кодами ASCII
.code

calc PROC
    mov rax, rcx        ; rax = код першої цифри
    sub rax, 48         ; rax = значення першої цифри
    add rax, rdx        ; + код другої цифри
    sub rax, 48         ; - код символу 0
    ret
calc ENDP

END
