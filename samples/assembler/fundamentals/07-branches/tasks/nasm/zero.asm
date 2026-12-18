; calc(items, count): обнуляє count елементів масиву int
section .text
global calc

calc:
    mov eax, 0
    mov rcx, rsi
    cld
    rep stosd                       ; чотири байти за крок
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
