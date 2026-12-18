# GNU as, синтаксис Intel без префіксів % перед регістрами
    .intel_syntax noprefix

    .data
bonus:
    .quad 100

    .text
    .globl calc
calc:
    mov rax, [rdi]                  # перший елемент
    add rax, [rdi+rsi*8-8]          # останній елемент
    add rax, [rip+bonus]            # значення змінної
    ret

    .section .note.GNU-stack,"",@progbits
