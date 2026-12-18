; calc() = розмір щільної структури * 1000 + розмір вирівняної
struc Dense                         ; без вирівнювання: поля впритул
    .letter:    resb 1
    .age:       resd 1
    .points:    resq 1
    .year:      resw 1
endstruc

struc Student
    .letter:    resb 1
                alignb 4
    .age:       resd 1
                alignb 8
    .points:    resq 1
    .year:      resw 1
                alignb 8
endstruc

section .text
global calc

calc:
    mov rax, Dense_size
    imul rax, rax, 1000
    add rax, Student_size
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
