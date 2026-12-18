; лінійний і двійковий пошук у відсортованому масиві
default rel
section .text
global linear, binary

linear:
    xor eax, eax                    ; номер
.next:
    cmp rax, rsi
    jae .missing
    cmp [rdi+rax*8], rdx
    je .done
    inc rax
    jmp .next
.missing:
    mov rax, -1
.done:
    ret

binary:
    xor eax, eax                    ; ліва межа відрізка
.halve:
    cmp rsi, 1                      ; rsi - довжина відрізка
    jbe .check
    mov r9, rsi
    shr r9, 1                       ; половина довжини
    lea r10, [rax+r9]               ; середина
    cmp [rdi+r10*8], rdx
    cmovle rax, r10                 ; ключ не лівіше середини
    sub rsi, r9
    jmp .halve
.check:
    cmp [rdi+rax*8], rdx
    je .found
    mov rax, -1
.found:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
