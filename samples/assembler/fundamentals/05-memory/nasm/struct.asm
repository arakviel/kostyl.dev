; calc(s) = s->age + s->points + s->year; у s->letter записати 'B'
struc Student
    .letter:    resb 1
                alignb 4            ; поля вирівнюємо, як у C++
    .age:       resd 1
                alignb 8
    .points:    resq 1
    .year:      resw 1
                alignb 8            ; хвіст структури
endstruc

section .text
global calc

calc:
    movsxd rax, dword [rdi + Student.age]       ; age, зміщення 4
    add rax, [rdi + Student.points]             ; points, зміщення 8
    movsx rdx, word [rdi + Student.year]        ; year, зміщення 16
    add rax, rdx
    mov byte [rdi + Student.letter], 'B'        ; letter, зміщення 0
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
