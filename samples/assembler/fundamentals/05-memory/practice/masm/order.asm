; calc(order) = price * count - discount, але не менше 0
Order STRUCT 8
    price       DWORD ?
    count       DWORD ?
    discount    QWORD ?
Order ENDS

.code

calc PROC
    movsxd rax, [rcx].Order.price
    movsxd rdx, [rcx].Order.count
    imul rax, rdx
    sub rax, [rcx].Order.discount
    cmp rax, 0
    jge done
    mov rax, 0              ; знижка більша за суму
done:
    ret
calc ENDP

END
