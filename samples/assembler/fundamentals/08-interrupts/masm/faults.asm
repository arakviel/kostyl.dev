; calc(a, b, c): a вибирає, яку подію викликати
;   0 - нічого, 1 - b / c, 2 - читання за адресою 0, 3 - ud2, 4 - cli, 5 - int3
.code

calc PROC
    mov rax, rdx                    ; rax = b
    cmp rcx, 1
    je do_divide
    cmp rcx, 2
    je do_null
    cmp rcx, 3
    je do_invalid
    cmp rcx, 4
    je do_privileged
    cmp rcx, 5
    je do_breakpoint
    ret

do_divide:
    cqo
    idiv r8                         ; виняток, якщо c = 0 або частка не вміщується
    ret
do_null:
    mov rax, 0
    mov rax, [rax]                  ; сторінки за адресою 0 немає
    ret
do_invalid:
    ud2                             ; гарантовано невідома інструкція
    ret
do_privileged:
    cli                             ; дозволена лише ядру
    ret
do_breakpoint:
    int 3                           ; точка зупинки
    ret
calc ENDP

END
