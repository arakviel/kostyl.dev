; calc(page_size, processors): розмір сторінки та кількість процесорів через sysconf
extern sysconf

_SC_PAGESIZE          equ 30        ; значення з <unistd.h> (glibc)
_SC_NPROCESSORS_ONLN  equ 84

section .text
global calc

calc:
    push rbx
    push r12
    sub rsp, 8
    mov rbx, rdi                    ; куди записати розмір сторінки
    mov r12, rsi                    ; куди записати кількість процесорів
    mov edi, _SC_PAGESIZE
    call sysconf wrt ..plt
    mov [rbx], rax
    mov edi, _SC_NPROCESSORS_ONLN
    call sysconf wrt ..plt
    mov [r12], rax
    add rsp, 8
    pop r12
    pop rbx
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
