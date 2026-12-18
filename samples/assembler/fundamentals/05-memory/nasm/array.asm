; calc(data, i, value): замінити data[i] на value, повернути старе значення + data[0]
section .text
global calc

calc:
    movsxd rax, dword [rdi + rsi*4]         ; rax = старе data[i]
    mov [rdi + rsi*4], edx                  ; data[i] = value
    movsxd r9, dword [rdi]                  ; r9 = data[0] уже після запису
    add rax, r9
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
