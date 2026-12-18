; calc(x) = probe(x): виклик функції C++ із вирівняним стеком
section .text
global calc
extern probe

calc:
    sub rsp, 8              ; вирівняти стек на 16 байтів
    call probe              ; x уже в RDI
    add rsp, 8
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
