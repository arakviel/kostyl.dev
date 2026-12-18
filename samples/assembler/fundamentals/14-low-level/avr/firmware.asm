; Прошивка в мініатюрі: таблиця векторів, startup-код, головний цикл, обробник і сторожовий таймер.
; Збірка зі зависанням для перевірки сторожового таймера: avra -D FREEZE -I /usr/share/avra firmware.asm
.include "m328Pdef.inc"

.equ TICK_TOP = 6249                ; 6250 тактів таймера по 16 мкс = 100 мс (CTC, дільник 256)
.equ LED_STATUS = PB4               ; світиться, якщо перше скидання викликав сторожовий таймер
.equ LED_BLINK  = PB5

.dseg
.org SRAM_START
data_begin:                         ; ініціалізовані змінні: початкові значення лежать у Flash
period:      .byte 1                ; скільки тіків між перемиканнями світлодіода
led_mask:    .byte 1                ; який біт PORTB перемикати
data_end:
bss_begin:                          ; змінні, що стартують із нуля
ticks:       .byte 1                ; лічильник тіків; змінює лише головний цикл
tick_flag:   .byte 1                ; прапор від обробника до головного циклу
blinks:      .byte 1                ; скільки разів перемкнуто світлодіод
reset_cause: .byte 1                ; вміст MCUSR після скидання
bss_end:

.cseg
.org 0
    rjmp reset                      ; вектор скидання
.org OC1Aaddr
    rjmp timer1_tick                ; вектор «збіг A таймера 1»

.org INT_VECTORS_SIZE
data_init:  .db 3, (1 << LED_BLINK) ; початкові значення period і led_mask

reset:
    clr r1                          ; r1 = 0 назавжди: так само робить avr-gcc
    out SREG, r1                    ; прапорці в нуль, переривання вимкнені
    ldi r16, high(RAMEND)
    out SPH, r16
    ldi r16, low(RAMEND)
    out SPL, r16

    in r17, MCUSR                   ; чому сталося скидання
    out MCUSR, r1                   ; очистити прапорці, інакше не вимкнути WDT

    ldi ZL, low(data_init * 2)      ; копіювання .data: Flash -> SRAM
    ldi ZH, high(data_init * 2)
    ldi XL, low(data_begin)
    ldi XH, high(data_begin)
    ldi r16, data_end - data_begin
copy_data:
    lpm r0, Z+                      ; байт із Flash
    st X+, r0                       ; байт в SRAM
    dec r16
    brne copy_data

    ldi XL, low(bss_begin)          ; обнулення .bss
    ldi XH, high(bss_begin)
    ldi r16, bss_end - bss_begin
clear_bss:
    st X+, r1
    dec r16
    brne clear_bss

    sts reset_cause, r17            ; зберегти причину скидання

    ldi r16, (1 << LED_STATUS) | (1 << LED_BLINK)
    out DDRB, r16                   ; два виходи
    sbrc r17, WDRF                  ; скидання від сторожового таймера?
    sbi PORTB, LED_STATUS           ; так: засвітити LED_STATUS

    wdr
    ldi r16, (1 << WDCE) | (1 << WDE)
    sts WDTCSR, r16                 ; дозволити зміну налаштувань (діє 4 такти)
    ldi r16, (1 << WDE) | (1 << WDP2) | (1 << WDP1)
    sts WDTCSR, r16                 ; скидання, якщо немає wdr довше 1 с

    ldi r16, high(TICK_TOP)
    sts OCR1AH, r16
    ldi r16, low(TICK_TOP)
    sts OCR1AL, r16
    ldi r16, (1 << WGM12) | (1 << CS12)
    sts TCCR1B, r16                 ; CTC, дільник 256
    ldi r16, 1 << OCIE1A
    sts TIMSK1, r16                 ; переривання за збігом
    ldi r16, 1 << SE
    out SMCR, r16                   ; sleep переведе ядро в режим Idle

main_loop:
    cli                             ; перевірка прапора й сон не повинні розділятися перериванням
    lds r16, tick_flag
    tst r16
    brne work
    sei
    sleep                           ; sei і наступна інструкція виконуються без розриву
    rjmp main_loop

work:
    sts tick_flag, r1               ; прийняти подію
    sei
    wdr                             ; головний цикл живий: відкласти скидання
    lds r16, ticks
    inc r16
    lds r17, period
    cp r16, r17
    brlo save_ticks                 ; період ще не минув
    clr r16
    lds r18, led_mask
    out PINB, r18                   ; запис 1 у PINx перемикає вивід
    lds r19, blinks
    inc r19
    sts blinks, r19
.ifdef FREEZE
    cpi r19, 4
    breq hang                       ; після четвертого перемикання «зависнути»
.endif
save_ticks:
    sts ticks, r16
    rjmp main_loop
.ifdef FREEZE
hang:
    rjmp hang                       ; обробник працює, але wdr більше ніхто не викликає
.endif

timer1_tick:                        ; обробник: лише повідомляє головний цикл
    push r16
    ldi r16, 1
    sts tick_flag, r16              ; ldi і sts не змінюють SREG, тому зберігати його не треба
    pop r16
    reti
