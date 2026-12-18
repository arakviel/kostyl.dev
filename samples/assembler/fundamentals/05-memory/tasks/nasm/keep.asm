; calc(x) = probe(x) + x: x зберігається в RBX через виклик
section .text
global calc
extern probe

calc:
    push rbx                ; RBX треба повернути; заодно стек вирівняно
    mov rbx, rdi            ; probe може змінити RDI
    call probe
    add rax, rbx
    pop rbx
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
