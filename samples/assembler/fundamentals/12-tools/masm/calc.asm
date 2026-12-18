; найбільший елемент масиву: RCX = адреса, RDX = кількість
.code

calc PROC
    xor rax, rax            ; для порожнього масиву результат 0
    test rdx, rdx
    jle done
    mov rax, [rcx]          ; перший елемент стає максимумом
    mov r8, 1               ; індекс наступного елемента
next:
    cmp r8, rdx
    jge done
    cmp [rcx+r8*8], rax
    jle skip
    mov rax, [rcx+r8*8]     ; знайдено більший
skip:
    inc r8
    jmp next
done:
    ret
calc ENDP

END
