; calc(a, b) = a * b зсувами та додаванням
section .text
global calc

calc:
    mov r9, rdi             ; множене: щоразу подвоюється
    mov r10, rsi            ; множник: щоразу коротшає
    mov rax, 0              ; добуток
.next:
    test r10, r10
    jz .done                ; у множнику не лишилося одиниць
    shr r10, 1              ; молодший біт множника в CF
    jnc .skip               ; біт 0: нічого не додавати
    add rax, r9
.skip:
    shl r9, 1               ; множене * 2
    jmp .next
.done:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
