; calc(a, b, c) = a + b - c + FEE - discount + base
default rel

FEE         equ 50                  ; символьна константа

section .rodata
discount:   dq 5                    ; дані лише для читання

section .data
base:       dq 100                  ; дані з початковим значенням

section .bss
last:       resq 1                  ; місце без початкового значення

section .text
global calc

calc:
    mov rax, rdi                    ; rax = a
    add rax, rsi                    ; rax = a + b
    sub rax, rdx                    ; rax = a + b - c
    add rax, FEE                    ; + 50
    sub rax, [discount]             ; - 5
    mov [last], rax                 ; запис у пам'ять
    add rax, [base]                 ; + 100
    rett                            ; помилка: описка замість ret

section .note.GNU-stack noalloc noexec nowrite progbits
