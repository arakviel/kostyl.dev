; навмисна помилка: під час call стек не вирівняний
section .text
global calc
extern probe

calc:
    call probe              ; перед call нічого не відняли
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
