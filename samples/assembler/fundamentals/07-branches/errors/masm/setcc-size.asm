; setcc записує лише один байт
.code

calc PROC
    cmp rcx, rdx
    setg rax                        ; помилка: потрібен 8-бітний операнд
    ret
calc ENDP

END
