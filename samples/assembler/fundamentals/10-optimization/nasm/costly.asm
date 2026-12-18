; div проти множення, loop проти dec і jnz
default rel
section .text
global tenth_div, tenth_mul, spin_loop, spin_dec

tenth_div:
    xor r9d, r9d                    ; сума
    mov r8d, 10
.again:
    mov rax, [rdi]
    xor edx, edx
    div r8                          ; rax = x / 10
    add r9, rax
    add rdi, 8
    dec rsi
    jnz .again
    mov rax, r9
    ret

tenth_mul:
    xor r9d, r9d                    ; сума
    mov r8, 0xCCCCCCCCCCCCCCCD      ; (2^67 + 2) / 10
.next:
    mov rax, [rdi]
    mul r8                          ; rdx:rax = x * r8
    shr rdx, 3                      ; rdx = x / 10
    add r9, rdx
    add rdi, 8
    dec rsi
    jnz .next
    mov rax, r9
    ret

spin_loop:
    mov rcx, rdi
.back:
    loop .back
    ret

spin_dec:
    mov rcx, rdi
.down:
    dec rcx
    jnz .down
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
