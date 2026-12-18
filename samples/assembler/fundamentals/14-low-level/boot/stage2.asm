; Другий етап: карта пам'яті від BIOS і перехід у захищений режим.
; Завантажується першим етапом за адресою 0x7E00 і займає два сектори.
bits 16
org 0x7E00

CODE_SEL equ 0x08               ; селектор коду: другий дескриптор GDT
DATA_SEL equ 0x10               ; селектор даних: третій дескриптор GDT

stage2:
    call serial_init
    mov si, msg_stage2
    call puts

    ; --- карта пам'яті: int 0x15, EAX = 0xE820 ---
    mov si, msg_map
    call puts
    xor ebx, ebx                ; EBX = 0: почати з першого запису
    mov di, map_entry
.next_entry:
    mov eax, 0xE820
    mov edx, 0x534D4150         ; "SMAP"
    mov ecx, 24                 ; розмір буфера
    int 0x15
    jc .map_done                ; CF = 1: записів більше немає
    cmp eax, 0x534D4150         ; BIOS повертає "SMAP" в EAX
    jne .map_done
    mov si, msg_base
    call puts
    mov eax, [di + 4]           ; база: старша частина
    call puthex32
    mov eax, [di]               ; база: молодша частина
    call puthex32
    mov si, msg_length
    call puts
    mov eax, [di + 12]
    call puthex32
    mov eax, [di + 8]
    call puthex32
    mov si, msg_type
    call puts
    mov ax, [di + 16]           ; 1 = вільна, інші значення = зарезервована
    call puthex16
    call newline
    test ebx, ebx               ; EBX = 0: це був останній запис
    jnz .next_entry
.map_done:

    ; --- лінія A20: доступ до пам'яті вище 1 МіБ ---
    in al, 0x92
    or al, 2
    out 0x92, al

    mov si, msg_enter
    call puts

    ; --- перехід у захищений режим ---
    cli                         ; обробники реального режиму більше не діють
    lgdt [gdt_ptr]              ; повідомити процесору адресу таблиці GDT
    mov eax, cr0
    or eax, 1                   ; біт PE у CR0
    mov cr0, eax
    jmp CODE_SEL:protected      ; далекий перехід завантажує CS з GDT

%include "lib.inc"

msg_stage2: db "stage 2: running at 0x7E00", 13, 10, 0
msg_map:    db "memory map from BIOS (int 0x15, 0xE820):", 13, 10, 0
msg_base:   db "  base ", 0
msg_length: db "  length ", 0
msg_type:   db "  type ", 0
msg_enter:  db "stage 2: switching to protected mode", 13, 10, 0
map_entry:  times 24 db 0

align 8
gdt:
    dq 0                        ; нульовий дескриптор обов'язковий
    dq 0x00CF9A000000FFFF       ; код: база 0, межа 4 ГіБ, 32 біти, кільце 0
    dq 0x00CF92000000FFFF       ; дані: база 0, межа 4 ГіБ, читання й запис
gdt_end:
gdt_ptr:
    dw gdt_end - gdt - 1        ; розмір таблиці мінус 1
    dd gdt                      ; лінійна адреса таблиці

bits 32
protected:
    mov ax, DATA_SEL            ; усі сегменти вказують на дескриптор даних
    mov ds, ax
    mov es, ax
    mov fs, ax
    mov gs, ax
    mov ss, ax
    mov esp, 0x7C00

    mov esi, pm_msg_hello
    call pm_puts

    mov esi, pm_msg_cs
    call pm_puts
    mov eax, 0
    mov ax, cs
    call pm_puthex32            ; CS тепер містить селектор, а не частину адреси

    mov esi, pm_msg_cr0
    call pm_puts
    mov eax, cr0
    call pm_puthex32            ; біт 0 (PE) = 1

    mov dword [0x00200000], 0x12345678      ; адреса 2 МіБ: у реальному режимі недосяжна
    mov esi, pm_msg_high
    call pm_puts
    mov eax, [0x00200000]
    call pm_puthex32
    mov esi, pm_msg_end
    call pm_puts

    mov dword [0xB8000], 0x1F321F33         ; "32" білим на синьому: текстовий буфер VGA

    mov al, 0
    out 0xF4, al                ; завершити емулятор
    hlt

pm_putc:                        ; AL -> COM1, прямим записом у порт
    push edx
    push eax
    mov dx, 0x3FD               ; регістр стану лінії
.wait:
    in al, dx
    test al, 0x20               ; передавач вільний?
    jz .wait
    pop eax
    mov dx, 0x3F8
    out dx, al
    pop edx
    ret

pm_puts:                        ; рядок DS:ESI, що закінчується нулем
    lodsb
    test al, al
    jz .done
    call pm_putc
    jmp pm_puts
.done:
    ret

pm_puthex32:                    ; EAX вісьмома шістнадцятковими цифрами
    push ecx
    push ebx
    push eax
    mov ecx, 8
.next:
    rol eax, 4
    mov ebx, eax
    and ebx, 0x0F
    push eax
    mov al, [pm_digits + ebx]
    call pm_putc
    pop eax
    loop .next
    pop eax
    pop ebx
    pop ecx
    ret

pm_digits:    db "0123456789ABCDEF"
pm_msg_hello: db "stage 2: now in 32-bit protected mode", 13, 10, 0
pm_msg_cs:    db "  CS  = ", 0
pm_msg_cr0:   db 13, 10, "  CR0 = ", 0
pm_msg_high:  db 13, 10, "  [0x00200000] = ", 0
pm_msg_end:   db 13, 10, 0

%if ($ - $$) > 1024
%error "другий етап не вміщується в два сектори"
%endif
times 1024 - ($ - $$) db 0
