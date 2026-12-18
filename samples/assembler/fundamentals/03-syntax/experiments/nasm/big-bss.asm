section .bss
big:    resb 1000000           ; у файлі лише розмір

section .text
global calc
calc:
    ret
section .note.GNU-stack noalloc noexec nowrite progbits
