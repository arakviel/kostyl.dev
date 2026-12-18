; calc(a) = numbers[0] + numbers[1] + numbers[2], де перші два записує сама функція
.data
numbers     DWORD 10, 20, 30, 40

.code

calc PROC
    mov rax, OFFSET numbers         ; rax = адреса першого елемента
    mov [rax], ecx                  ; numbers[0] = a: розмір задає регістр ECX
    mov DWORD PTR [rax + 4], 7      ; numbers[1] = 7: регістра немає, потрібен PTR
    mov edx, [rax]                  ; edx = numbers[0]
    add edx, [rax + 4]              ; + numbers[1]
    add edx, [rax + 8]              ; + numbers[2]
    mov eax, edx                    ; результат
    ret
calc ENDP

END
