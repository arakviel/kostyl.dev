// Виконує HEX-файл ATmega328P у libsimavr і друкує те, що видно «зовні»:
// зміни виходів, байти послідовного порту, вміст SRAM та EEPROM, такти уві сні.
// Build:  gcc avrlab.c -o avrlab -I/usr/include/simavr -lsimavr
// Запуск: ./avrlab файл.hex мілісекунди [опції]
//   -p B|D          показувати зміни PORTx (можна двічі)
//   -w D6           міряти заповнення сигналу на виводі
//   -a мВ           напруга на вході ADC0
//   -r текст        надіслати текст у UART (через 20 мс після старту)
//   -m адреса:n     після зупинки вивести n байтів SRAM
//   -e адреса:n     після зупинки вивести n байтів EEPROM
//   -n разів        перезапустити мікроконтролер (EEPROM зберігається)
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#include "sim_avr.h"
#include "sim_hex.h"
#include "avr_adc.h"
#include "avr_eeprom.h"
#include "avr_ioport.h"
#include "avr_uart.h"

#define F_CPU 16000000UL

static avr_t *avr;
static unsigned long long asleep;
static avr_cycle_count_t last_edge, high_time, low_time;

static double ms(void) { return avr->cycle * 1000.0 / F_CPU; }

static void on_port(struct avr_irq_t *irq, uint32_t value, void *param)
{
    static int last[128];
    char name = *(const char *)param;
    if ((int)value == last[(int)name])
        return;
    last[(int)name] = (int)value;
    printf("%10.3f ms  такт %-9llu PORT%c = 0x%02X\n", ms(), (unsigned long long)avr->cycle, name, value);
}

static void on_wave(struct avr_irq_t *irq, uint32_t value, void *param)
{
    static int last = -1;
    if ((int)value == last)
        return;
    if (last == 1)
        high_time = avr->cycle - last_edge;
    if (last == 0)
        low_time = avr->cycle - last_edge;
    last = (int)value;
    last_edge = avr->cycle;
}

static void on_uart(struct avr_irq_t *irq, uint32_t value, void *param)
{
    if (value != '\r')
        putchar((int)value);
    fflush(stdout);
}

static void on_sleep(avr_t *mcu, avr_cycle_count_t cycles) { asleep += cycles + 1; }

static void dump(const char *title, const uint8_t *bytes, unsigned address, unsigned count)
{
    printf("%s 0x%04X:", title, address);
    for (unsigned i = 0; i < count; i++)
        printf(" %02X", bytes[i]);
    printf("\n");
}

int main(int argc, char *argv[])
{
    if (argc < 3) {
        fprintf(stderr, "avrlab file.hex milliseconds [options]\n");
        return 1;
    }
    ihex_chunk_p chunk = NULL;          // HEX може мати пропуски: читаємо всі шматки
    int chunks = read_ihex_chunks(argv[1], &chunk);
    if (chunks <= 0) {
        fprintf(stderr, "не читається %s\n", argv[1]);
        return 1;
    }
    avr = avr_make_mcu_by_name("atmega328p");
    avr_init(avr);
    avr->frequency = F_CPU;
    avr->vcc = avr->avcc = avr->aref = 5000;
    avr->sleep = on_sleep;
    avr->log = LOG_NONE;
    for (int i = 0; i < chunks; i++)
        memcpy(avr->flash + chunk[i].baseaddr, chunk[i].data, chunk[i].size);
    avr->codeend = avr->flashend;

    uint32_t flags = 0;
    avr_ioctl(avr, AVR_IOCTL_UART_GET_FLAGS('0'), &flags);
    flags &= ~AVR_UART_FLAG_STDIO;
    avr_ioctl(avr, AVR_IOCTL_UART_SET_FLAGS('0'), &flags);
    avr_irq_register_notify(avr_io_getirq(avr, AVR_IOCTL_UART_GETIRQ('0'), UART_IRQ_OUTPUT), on_uart, NULL);

    static char names[] = "BCD";
    const char *input = NULL, *sram = NULL, *eeprom = NULL;
    int millivolts = -1, runs = 1, wave = 0;
    for (int i = 3; i + 1 < argc; i += 2) {
        const char *value = argv[i + 1];
        switch (argv[i][1]) {
        case 'p':
            avr_irq_register_notify(avr_io_getirq(avr, AVR_IOCTL_IOPORT_GETIRQ(value[0]), IOPORT_IRQ_REG_PORT),
                                    on_port, strchr(names, value[0]));
            break;
        case 'w':
            wave = 1;
            avr_irq_register_notify(avr_io_getirq(avr, AVR_IOCTL_IOPORT_GETIRQ(value[0]), value[1] - '0'),
                                    on_wave, NULL);
            break;
        case 'a': millivolts = atoi(value); break;
        case 'r': input = value; break;
        case 'm': sram = value; break;
        case 'e': eeprom = value; break;
        case 'n': runs = atoi(value); break;
        }
    }

    for (int run = 1; run <= runs; run++) {
        if (run > 1)
            avr_reset(avr);
        if (millivolts >= 0)
            avr_raise_irq(avr_io_getirq(avr, AVR_IOCTL_ADC_GETIRQ, ADC_IRQ_ADC0), millivolts);
        avr_cycle_count_t begin = avr->cycle;
        avr_cycle_count_t limit = begin + (avr_cycle_count_t)atol(argv[2]) * (F_CPU / 1000);
        avr_cycle_count_t next_input = begin + 20 * (F_CPU / 1000);
        const char *to_send = input;
        while (avr->cycle < limit) {
            if (to_send && *to_send && avr->cycle >= next_input) {
                avr_raise_irq(avr_io_getirq(avr, AVR_IOCTL_UART_GETIRQ('0'), UART_IRQ_INPUT), (uint8_t)*to_send++);
                next_input = avr->cycle + 2 * (F_CPU / 1000);
            }
            int state = avr_run(avr);
            if (state == cpu_Done || state == cpu_Crashed)
                break;
        }

        unsigned address, count;
        if (sram && sscanf(sram, "%x:%u", &address, &count) == 2)
            dump("SRAM", avr->data + address, address, count);
        if (eeprom && sscanf(eeprom, "%x:%u", &address, &count) == 2) {
            static uint8_t buffer[1024];
            avr_eeprom_desc_t desc = {.ee = buffer, .offset = address, .size = count};
            avr_ioctl(avr, AVR_IOCTL_EEPROM_GET, &desc);
            dump("EEPROM", desc.ee == buffer ? buffer : desc.ee, address, count);
        }
    }
    if (wave && high_time && low_time)
        printf("період %llu тактів, з них високий рівень %llu (%.1f %%)\n",
               (unsigned long long)(high_time + low_time), (unsigned long long)high_time,
               100.0 * high_time / (high_time + low_time));
    if (asleep)
        printf("усього %llu тактів: уві сні %llu, ядро працювало %llu\n", (unsigned long long)avr->cycle,
               asleep, (unsigned long long)avr->cycle - asleep);
    return 0;
}
