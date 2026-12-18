; програма без C++: лише асемблер, Linux x86-64
section .text
global _start

_start:
    mov edi, 7                  ; код завершення програми
    mov eax, 60                 ; номер системного виклику exit
    syscall                     ; передати керування ядру
section .note.GNU-stack noalloc noexec nowrite progbits
