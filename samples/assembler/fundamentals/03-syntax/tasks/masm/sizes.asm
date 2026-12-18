; calc() = розмір рядка title + розмір масиву values
.data
title1      BYTE  "Assembly", 0
titleLen    EQU   $ - title1

.data?
values      QWORD 10 DUP(?)

.code

calc PROC
    mov rax, titleLen               ; 9
    add rax, SIZEOF values          ; + 80
    ret
calc ENDP

END
