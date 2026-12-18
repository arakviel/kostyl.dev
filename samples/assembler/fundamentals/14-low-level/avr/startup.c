// Те саме на C: що додає avr-gcc до програми перед main.
// Збірка: avr-gcc -mmcu=atmega328p -Os -o startup.elf startup.c
#include <avr/io.h>
#include <avr/interrupt.h>

unsigned char period = 3;               // ініціалізована змінна: розділ .data
volatile unsigned char ticks;           // нульова змінна: розділ .bss

ISR(TIMER1_COMPA_vect) {
    ticks++;
}

int main(void) {
    DDRB |= 1 << PB5;
    OCR1A = 6249;
    TCCR1B = (1 << WGM12) | (1 << CS12);
    TIMSK1 = 1 << OCIE1A;
    sei();
    for (;;) {
        if (ticks >= period) {
            ticks = 0;
            PINB = 1 << PB5;
        }
    }
}
