; calc(a, b) = 1000*b + a: дві локальні змінні міняє місцями процедура exchange
.code

calc PROC
    push rbp
    mov rbp, rsp
    sub rsp, 16
    mov [rbp - 8], rcx          ; x = a
    mov [rbp - 16], rdx         ; y = b

    lea rcx, [rbp - 8]          ; адреса x
    lea rdx, [rbp - 16]         ; адреса y
    call exchange

    imul rax, QWORD PTR [rbp - 8], 1000
    add rax, [rbp - 16]

    mov rsp, rbp
    pop rbp
    ret
calc ENDP

; exchange(p, q): обміняти два QWORD за адресами
exchange PROC
    push QWORD PTR [rcx]        ; у стеку значення *p
    push QWORD PTR [rdx]        ; поверх нього значення *q
    pop QWORD PTR [rcx]         ; *p = старе *q
    pop QWORD PTR [rdx]         ; *q = старе *p
    ret
exchange ENDP

END
