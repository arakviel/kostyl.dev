section .data
big:    times 1000000 db 0     ; мільйон нулів зберігається у файлі

section .text
global calc
calc:
    ret
section .note.GNU-stack noalloc noexec nowrite progbits
