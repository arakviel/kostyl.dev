; runs.asm (NASM, System V AMD64): кількість серій, які створила б rb_encode
;
;   int64_t rb_count_runs(const uint8_t* src, uint64_t n)
;
; Вхід (System V):  rdi = src, rsi = n
; Усередині:        rcx = src, rdx = n, rax = кількість, r10 = довжина серії, r11 = байт
; Вихід:            rax = кількість серій (пар у результаті rb_encode)

section .text
global rb_count_runs

rb_count_runs:
    mov rcx, rdi
    mov rdx, rsi
    xor eax, eax
runs_next:
    test rdx, rdx
    jz runs_done
    movzx r11d, byte [rcx]
    mov r10d, 1
runs_scan:
    cmp r10, rdx
    jae runs_count
    cmp r10, 255
    jae runs_count
    cmp [rcx + r10], r11b
    jne runs_count
    inc r10
    jmp runs_scan
runs_count:
    inc rax                     ; серія знайдена; записувати її не потрібно
    add rcx, r10
    sub rdx, r10
    jmp runs_next
runs_done:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
