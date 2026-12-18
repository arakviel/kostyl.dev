# GNU as, синтаксис AT&T: джерело ліворуч, приймач праворуч
    .data
bonus:
    .quad 100

    .text
    .globl calc
calc:
    movq (%rdi), %rax               # перший елемент
    addq -8(%rdi,%rsi,8), %rax      # останній елемент
    addq bonus(%rip), %rax          # значення змінної
    ret

    .section .note.GNU-stack,"",@progbits
