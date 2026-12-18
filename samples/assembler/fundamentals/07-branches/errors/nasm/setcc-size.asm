; setcc записує лише один байт
section .text
global calc

calc:
    cmp rdi, rsi
    setg rax                        ; помилка: потрібен 8-бітний операнд
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
