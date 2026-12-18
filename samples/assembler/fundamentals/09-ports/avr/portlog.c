// Запускає HEX-файл у simavr і друкує кожну зміну виходів портів B і D.
// Кнопка на PD2: файл подій, рядки «мікросекунди рівень».
// Build:  gcc portlog.c -o portlog -I/usr/include/simavr -lsimavr -lelf
// Запуск: ./portlog blink.hex 2100            (тривалість у мілісекундах)
//         ./portlog toggle.hex 450 press.txt  (з натисканнями кнопки)
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#include "sim_avr.h"
#include "sim_hex.h"
#include "avr_ioport.h"

#define F_CPU 16000000UL

static avr_t *avr;

static void on_port(struct avr_irq_t *irq, uint32_t value, void *param)
{
    static int last[2] = {0, 0};
    const char *name = param;
    int i = name[0] == 'B' ? 0 : 1;
    if ((int)value == last[i])
        return;
    last[i] = (int)value;
    printf("%10.3f ms  такт %-9llu PORT%s = 0x%02X\n",
           avr->cycle * 1000.0 / F_CPU, (unsigned long long)avr->cycle, name, value);
}

static void set_button(int level)
{
    avr_ioport_external_t external = {.name = 'D', .mask = 1 << 2, .value = level << 2};
    avr_ioctl(avr, AVR_IOCTL_IOPORT_SET_EXTERNAL('D'), &external);
    avr_raise_irq(avr_io_getirq(avr, AVR_IOCTL_IOPORT_GETIRQ('D'), 2), level);
}

int main(int argc, char *argv[])
{
    if (argc < 3) {
        fprintf(stderr, "portlog file.hex milliseconds [events.txt]\n");
        return 1;
    }
    uint32_t size = 0, start = 0;
    uint8_t *code = read_ihex_file(argv[1], &size, &start);
    if (!code) {
        fprintf(stderr, "не читається %s\n", argv[1]);
        return 1;
    }
    avr = avr_make_mcu_by_name("atmega328p");
    avr_init(avr);
    avr->frequency = F_CPU;
    memcpy(avr->flash + start, code, size);
    avr->pc = start;
    avr->codeend = avr->flashend;

    avr_irq_register_notify(avr_io_getirq(avr, AVR_IOCTL_IOPORT_GETIRQ('B'), IOPORT_IRQ_REG_PORT), on_port, "B");
    avr_irq_register_notify(avr_io_getirq(avr, AVR_IOCTL_IOPORT_GETIRQ('D'), IOPORT_IRQ_REG_PORT), on_port, "D");

    FILE *events = argc > 3 ? fopen(argv[3], "r") : NULL;
    unsigned long at_us = 0;
    int level = 1, pending = 0;
    if (events)
        set_button(1);

    avr_cycle_count_t limit = (avr_cycle_count_t)atol(argv[2]) * (F_CPU / 1000);
    while (avr->cycle < limit) {
        if (events && !pending)
            pending = fscanf(events, "%lu %d", &at_us, &level) == 2;
        if (pending && avr->cycle >= (avr_cycle_count_t)at_us * (F_CPU / 1000000)) {
            set_button(level);
            pending = 0;
        }
        int state = avr_run(avr);
        if (state == cpu_Done || state == cpu_Crashed)
            break;
    }
    return 0;
}
