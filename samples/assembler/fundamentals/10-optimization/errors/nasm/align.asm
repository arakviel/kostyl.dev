; movdqa вимагає адресу, кратну 16
default rel
section .text
global calc

calc:
    sub rsp, 40
    movdqa xmm0, [rsp+4]                ; адреса не кратна 16
    movd eax, xmm0
    add rsp, 40
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
