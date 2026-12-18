// те саме, що timer-irq.asm, але мовою C (avr-gcc, avr-libc)
#include <avr/interrupt.h>
#include <avr/io.h>

ISR(TIMER1_COMPA_vect)
{
    PINB = 1 << PB5;
}

int main(void)
{
    DDRB |= 1 << PB5;
    OCR1A = 31249;
    TCCR1B = (1 << WGM12) | (1 << CS12);
    TIMSK1 = 1 << OCIE1A;
    sei();
    for (;;)
        ;
}
