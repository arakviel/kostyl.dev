; calc() = довжина прізвища без нуля + розмір масиву marks
default rel

section .data
surname:      db "Shevchenko", 0
surname_len   equ $ - surname - 1

section .bss
marks:        resw 30
marks_size    equ $ - marks

section .text
global calc

calc:
    mov rax, surname_len            ; 10
    add rax, marks_size             ; + 60
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
