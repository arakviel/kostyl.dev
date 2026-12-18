; помилка під час запуску: push без pop перед ret
.code

calc PROC
    push rcx            ; зберегли a
    mov rax, rcx
    add rax, rdx
    ret                 ; ret візьме зі стека a замість адреси повернення
calc ENDP

END
