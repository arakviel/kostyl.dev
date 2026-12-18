; calc() = total + total: значення прямо та через адресу
.data
total   QWORD 5000000000

.code

calc PROC
    mov rax, total          ; rax = вміст total
    lea rdx, total          ; rdx = адреса total
    add rax, [rdx]          ; той самий вміст, прочитаний за адресою
    ret
calc ENDP

END
