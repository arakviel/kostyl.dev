; runs.asm (MASM, Windows x64): кількість серій, які створила б rb_encode
;
;   int64_t rb_count_runs(const uint8_t* src, uint64_t n)
;
; Вхід (Windows x64):  rcx = src, rdx = n
; Усередині:           rax = кількість, r10 = довжина серії, r11 = байт
; Вихід:               rax = кількість серій (пар у результаті rb_encode)

.code

rb_count_runs PROC
    xor eax, eax
runs_next:
    test rdx, rdx
    jz runs_done
    movzx r11d, BYTE PTR [rcx]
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
rb_count_runs ENDP

END
