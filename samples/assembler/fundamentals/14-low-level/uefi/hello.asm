; Мінімальна програма UEFI: файл формату PE32+ зі складанням заголовка вручну.
; Збірка: nasm -f bin hello.asm -o hello.efi
bits 64
default rel

IMAGE_BASE equ 0x400000

; ---------- заголовок DOS: лише підпис і зсув заголовка PE ----------
dos_header:
    db 'M', 'Z'
    times 0x3C - ($ - $$) db 0
    dd pe_header                    ; e_lfanew: де починається "PE"

; ---------- заголовок PE ----------
pe_header:
    db 'P', 'E', 0, 0
    dw 0x8664                       ; Machine: x86-64
    dw 1                            ; кількість секцій
    dd 0, 0, 0                      ; час, таблиця символів, кількість символів
    dw optional_end - optional_header
    dw 0x0022                       ; виконуваний файл, адреси понад 2 ГіБ дозволені

optional_header:
    dw 0x020B                       ; PE32+ (64-бітний)
    db 0, 0                         ; версія компонувальника
    dd 0x1000                       ; розмір коду
    dd 0, 0                         ; розмір даних
    dd entry - $$                   ; AddressOfEntryPoint (RVA)
    dd 0x1000                       ; BaseOfCode
    dq IMAGE_BASE
    dd 0x1000                       ; SectionAlignment
    dd 0x1000                       ; FileAlignment: файл збігається з образом у пам'яті
    dw 0, 0, 0, 0, 0, 0             ; версії ОС, образу та підсистеми
    dd 0                            ; Win32VersionValue
    dd 0x2000                       ; SizeOfImage
    dd 0x1000                       ; SizeOfHeaders
    dd 0                            ; контрольна сума
    dw 10                           ; Subsystem: 10 = EFI_APPLICATION
    dw 0
    dq 0x100000, 0x1000             ; стек: резерв і початковий розмір
    dq 0x100000, 0x1000             ; купа
    dd 0
    dd 16                           ; кількість каталогів даних
    times 16 dq 0                   ; усі каталоги порожні
optional_end:

section_header:
    db '.text', 0, 0, 0
    dd 0x1000                       ; VirtualSize
    dd 0x1000                       ; VirtualAddress
    dd 0x1000                       ; SizeOfRawData
    dd 0x1000                       ; PointerToRawData
    dd 0, 0
    dw 0, 0
    dd 0x60000020                   ; код, виконання, читання

times 0x1000 - ($ - $$) db 0

; ---------- код ----------
; EFI_STATUS efi_main(EFI_HANDLE image, EFI_SYSTEM_TABLE* table), угода Microsoft x64
entry:
    push rbx
    sub rsp, 32                     ; тіньовий простір; разом із push RSP кратний 16
    mov rbx, rdx                    ; RBX = таблиця системи

    mov rcx, [rbx + 64]             ; ConOut: EFI_SIMPLE_TEXT_OUTPUT_PROTOCOL*
    lea rdx, [text_hello]
    call [rcx + 8]                  ; ConOut->OutputString(ConOut, text)

    mov rcx, [rbx + 64]
    lea rdx, [text_vendor]
    call [rcx + 8]
    mov rcx, [rbx + 64]
    mov rdx, [rbx + 24]             ; FirmwareVendor: рядок UCS-2 від прошивки
    call [rcx + 8]
    mov rcx, [rbx + 64]
    lea rdx, [text_newline]
    call [rcx + 8]

    mov rax, cr0                    ; програма UEFI працює в кільці 0: регістри CR доступні
    and eax, 1                      ; біт PE
    add al, '0'
    mov [text_cr0 + 2 * 13], ax
    mov rcx, [rbx + 64]
    lea rdx, [text_cr0]
    call [rcx + 8]

    mov dx, 0xF4                    ; isa-debug-exit
    xor eax, eax
    out dx, al                      ; кільце 0: порти доступні й тут
    add rsp, 32
    pop rbx
    xor eax, eax                    ; EFI_SUCCESS
    ret

text_hello:   dw __utf16__("Hello from a UEFI application"), 13, 10, 0
text_vendor:  dw __utf16__("firmware vendor: "), 0
text_newline: dw 13, 10, 0
text_cr0:     dw __utf16__("CR0 bit PE = ?"), 13, 10, 0

times 0x2000 - ($ - $$) db 0
