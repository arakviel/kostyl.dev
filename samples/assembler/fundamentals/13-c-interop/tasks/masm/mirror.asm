; Point calc(Point p): поміняти x та y місцями
.code

calc PROC
    mov rax, rcx                ; уся структура в RCX
    ror rax, 32                 ; обмін половинами
    ret                         ; 8-байтну структуру повертають у RAX
calc ENDP

END
