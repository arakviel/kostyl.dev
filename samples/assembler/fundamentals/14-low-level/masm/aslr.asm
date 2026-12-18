; void* where_am_i()  повертає поточне значення RSP
.code

where_am_i PROC
    mov rax, rsp
    ret
where_am_i ENDP

END
