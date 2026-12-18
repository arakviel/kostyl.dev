; calc(права): дозволити запис, заборонити запуск, перемкнути «прихований»
FLAG_READ   equ 1           ; біт 0
FLAG_WRITE  equ 2           ; біт 1
FLAG_EXEC   equ 4           ; біт 2
FLAG_HIDDEN equ 8           ; біт 3

section .text
global calc

calc:
    mov rax, rdi            ; rax = поточні права
    or rax, FLAG_WRITE      ; дозволити запис
    and rax, ~FLAG_EXEC     ; заборонити запуск
    xor rax, FLAG_HIDDEN    ; перемкнути «прихований»
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
