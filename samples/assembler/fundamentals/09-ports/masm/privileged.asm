; calc(port, what): what = 0 — in, 1 — out, 2 — cli
.code

calc PROC
    mov r8, rdx             ; r8 = яку інструкцію виконати
    mov rdx, rcx            ; dx = номер порту
    cmp r8, 1
    je do_out
    cmp r8, 2
    je do_cli
    mov eax, 0
    in al, dx               ; прочитати байт із порту
    ret
do_out:
    mov al, 0
    out dx, al              ; записати байт у порт
    mov eax, 0
    ret
do_cli:
    cli                     ; заборонити переривання
    mov eax, 0
    ret
calc ENDP

END
