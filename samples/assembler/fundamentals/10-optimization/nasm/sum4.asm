; сума масиву: розгортання в чотири рази з чотирма сумами та залишком
default rel
section .text
global calc

calc:
    lea rsi, [rdi+rsi*8]            ; rsi = кінець масиву
    mov rdx, rsi
    sub rdx, rdi                    ; розмір масиву в байтах
    and rdx, -32                    ; лише повні четвірки по 32 байти
    add rdx, rdi                    ; rdx = кінець четвірок
    xor eax, eax                    ; чотири суми
    xor r8d, r8d
    xor r9d, r9d
    xor r10d, r10d
    jmp .check4
.four:
    add rax, [rdi]
    add r8, [rdi+8]
    add r9, [rdi+16]
    add r10, [rdi+24]
    add rdi, 32
.check4:
    cmp rdi, rdx
    jb .four
    add rax, r8                     ; чотири суми в одну
    add r9, r10
    add rax, r9
    jmp .check1
.one:                               ; залишок: від 0 до 3 елементів
    add rax, [rdi]
    add rdi, 8
.check1:
    cmp rdi, rsi
    jb .one
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
