; calc(): читає два числа функцією scanf і повертає їхню суму, -1 у разі помилки
default rel
extern scanf

section .rodata
fmt: db "%lld %lld", 0

section .text
global calc

calc:
    sub rsp, 24                 ; 8 під x, 8 під y, 8 вирівнювання
    lea rdi, [fmt]
    lea rsi, [rsp]              ; адреса x
    lea rdx, [rsp+8]            ; адреса y
    xor eax, eax
    call scanf wrt ..plt
    cmp eax, 2                  ; скільки значень прочитано
    jne .failed
    mov rax, [rsp]
    add rax, [rsp+8]
    jmp .done
.failed:
    mov rax, -1
.done:
    add rsp, 24
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
