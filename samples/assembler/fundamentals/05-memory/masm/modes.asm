; calc(i): одна сума, шість режимів адресації
.data
numbers     DWORD 10, 20, 30, 40, 50

.code

calc PROC
    mov eax, 5                      ; безпосередній: число записане в інструкції
    mov r9d, eax                    ; регістровий: копія з регістра
    add eax, [numbers]              ; прямий: адреса за іменем, +10
    lea r8, [numbers]               ; r8 = адреса початку масиву
    add eax, [r8]                   ; непрямий: адреса в регістрі, +10
    add eax, [r8 + 8]               ; база і зміщення: третій елемент, +30
    add eax, [r8 + rcx*4]           ; база та індекс із масштабом: numbers[i]
    add eax, [r8 + rcx*4 + 4]       ; те саме і зміщення: numbers[i + 1]
    ret
calc ENDP

END
