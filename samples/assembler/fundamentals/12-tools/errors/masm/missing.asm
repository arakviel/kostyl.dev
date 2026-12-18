; функцію array_sum оголошено, але її модуль не передано лінкеру
EXTERN array_sum:PROC

.code
calc PROC
    sub rsp, 40
    call array_sum
    add rsp, 40
    ret
calc ENDP
END
