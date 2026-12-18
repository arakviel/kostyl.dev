; зсуви та обертання молодшого байта a
section .text
global calc

calc:
    mov rax, rdi            ; a = 181 = 10110101
    sar al, 1               ; арифметичний зсув праворуч
    shr al, 1               ; логічний зсув праворуч
    shl al, 2               ; зсув ліворуч на 2
    rol al, 4               ; обертання ліворуч на 4
    ror al, 1               ; обертання праворуч на 1
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
