; calc(a, b, c): a вибирає, яку подію викликати
;   0 - нічого, 1 - b / c, 2 - читання за адресою 0, 3 - ud2, 4 - cli, 5 - int3
section .text
global calc

calc:
    mov rax, rsi                    ; rax = b
    mov r8, rdx                     ; r8 = c: cqo перезапише RDX
    cmp rdi, 1
    je .divide
    cmp rdi, 2
    je .null
    cmp rdi, 3
    je .invalid
    cmp rdi, 4
    je .privileged
    cmp rdi, 5
    je .breakpoint
    ret

.divide:
    cqo
    idiv r8                         ; виняток, якщо c = 0 або частка не вміщується
    ret
.null:
    mov rax, 0
    mov rax, [rax]                  ; сторінки за адресою 0 немає
    ret
.invalid:
    ud2                             ; гарантовано невідома інструкція
    ret
.privileged:
    cli                             ; дозволена лише ядру
    ret
.breakpoint:
    int3                            ; точка зупинки
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
