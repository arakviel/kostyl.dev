; calc(port, what): what = 0 — in, 1 — out, 2 — cli
section .text
global calc

calc:
    mov r8, rsi             ; r8 = яку інструкцію виконати
    mov rdx, rdi            ; dx = номер порту
    cmp r8, 1
    je .do_out
    cmp r8, 2
    je .do_cli
    mov eax, 0
    in al, dx               ; прочитати байт із порту
    ret
.do_out:
    mov al, 0
    out dx, al              ; записати байт у порт
    mov eax, 0
    ret
.do_cli:
    cli                     ; заборонити переривання
    mov eax, 0
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
