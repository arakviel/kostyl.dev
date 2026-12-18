; calc(order) = price * count - discount, але не менше 0
struc Order
    .price:     resd 1
    .count:     resd 1
    .discount:  resq 1
endstruc

section .text
global calc

calc:
    movsxd rax, dword [rdi + Order.price]
    movsxd rdx, dword [rdi + Order.count]
    imul rax, rdx
    sub rax, [rdi + Order.discount]
    cmp rax, 0
    jge .done
    mov rax, 0              ; знижка більша за суму
.done:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
