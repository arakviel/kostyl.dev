; calc(a, b) = 1000*b + a: дві локальні змінні міняє місцями процедура exchange
section .text
global calc

calc:
    push rbp
    mov rbp, rsp
    sub rsp, 16
    mov [rbp - 8], rdi          ; x = a
    mov [rbp - 16], rsi         ; y = b

    lea rdi, [rbp - 8]          ; адреса x
    lea rsi, [rbp - 16]         ; адреса y
    call exchange

    imul rax, qword [rbp - 8], 1000
    add rax, [rbp - 16]

    mov rsp, rbp
    pop rbp
    ret

; exchange(p, q): обміняти два QWORD за адресами
exchange:
    push qword [rdi]            ; у стеку значення *p
    push qword [rsi]            ; поверх нього значення *q
    pop qword [rdi]             ; *p = старе *q
    pop qword [rsi]             ; *q = старе *p
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
