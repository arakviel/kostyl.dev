; навмисна помилка: під час call стек не вирівняний
EXTERN probe:PROC

.code

calc PROC
    sub rsp, 32             ; тіньовий простір є, вирівнювання немає
    call probe
    add rsp, 32
    ret
calc ENDP

END
