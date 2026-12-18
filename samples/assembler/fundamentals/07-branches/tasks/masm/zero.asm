; calc(items, count): обнуляє count елементів масиву int
.code

calc PROC
    mov r10, rdi
    mov rdi, rcx
    mov eax, 0
    mov rcx, rdx
    cld
    rep stosd                       ; чотири байти за крок
    mov rdi, r10
    ret
calc ENDP

END
