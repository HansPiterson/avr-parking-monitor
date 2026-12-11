/*****************************************************
 Parking Monitor (vehicle count + ambient light)
 Chip     : ATmega8535, 8 MHz crystal
 Compiler : CodeVisionAVR 3.x (alcd.h, PINx.n bit access)

 Wiring:
  - LCD 16x2 (LM016L) : RS=PB1, RW=PB2, E=PD2, D4..D7=PD4..PD7
                        (Project > Configure > C Compiler > Libraries >
                        Alphanumeric LCD)
  - SENSOR button     : PC0 (vehicle enters, active LOW, 10k pull-up)
  - RESET button      : PC1 (active LOW, internal pull-up)
  - Buzzer            : PB0
  - LDR divider with 10k : PA0/ADC0, Vref = AVCC
      VCC -- LDR -- PA0 -- R10k -- GND  (brighter light, higher ADC)
  - USART TX (PD1)    : Virtual Terminal + COMPIM, 9600 8N1
*****************************************************/

#include <mega8535.h>
#include <alcd.h>
#include <delay.h>
#include <stdio.h>

#define BTN_SENSOR      PINC.0
#define BTN_RESET       PINC.1
#define BUZZER          PORTB.0

#define CAPACITY        20     // buzzer on when vehicles >= 20
#define DARK_THRESHOLD  20     // buzzer on when light <= 20 %

unsigned int vehicles = 0;

// Read the 10-bit ADC, Vref = AVCC
unsigned int read_adc(unsigned char channel)
{
    ADMUX = 0x40 | (channel & 0x07);   // REFS0=1 (AVCC)
    delay_us(10);
    ADCSRA |= (1 << ADSC);
    while ((ADCSRA & (1 << ADIF)) == 0);
    ADCSRA |= (1 << ADIF);
    return ADCW;
}

// Light intensity in percent (0..100)
unsigned char read_light(void)
{
    unsigned long adc = read_adc(0);
    return (unsigned char)((adc * 100) / 1023);
}

void main(void)
{
    char line[17];
    unsigned char light;

    DDRB  = 0x01;     // PB0 buzzer
    PORTB = 0x00;
    DDRC  = 0x00;     // PC0, PC1 button inputs
    PORTC = 0x03;     // pull-ups on PC0, PC1

    ADCSRA = 0x86;    // ADC on, prescaler 64 (125 kHz @ 8 MHz)

    UCSRA = 0x00;     // USART TX 9600 8N1 @ 8 MHz
    UCSRB = 0x08;
    UCSRC = 0x86;
    UBRRH = 0x00;
    UBRRL = 51;

    lcd_init(16);
    lcd_clear();
    lcd_gotoxy(0, 0);
    lcd_putsf("Parking Monitor");
    lcd_gotoxy(0, 1);
    lcd_putsf("ATmega8535");
    delay_ms(1000);
    lcd_clear();

    while (1)
    {
        // Vehicle entry sensor (debounced, counts once per press)
        if (BTN_SENSOR == 0)
        {
            delay_ms(20);
            if (BTN_SENSOR == 0)
            {
                vehicles++;
                while (BTN_SENSOR == 0);
                delay_ms(20);
            }
        }

        // Reset the vehicle count
        if (BTN_RESET == 0)
        {
            delay_ms(20);
            if (BTN_RESET == 0) vehicles = 0;
        }

        light = read_light();

        // Buzzer: lot full or too dark
        if (vehicles >= CAPACITY || light <= DARK_THRESHOLD)
            BUZZER = 1;
        else
            BUZZER = 0;

        // Every LCD line is at most 16 characters so it fits line[17]
        lcd_gotoxy(0, 0);
        if (vehicles >= CAPACITY)
            sprintf(line, "Cars: %u FULL  ", vehicles);
        else
            sprintf(line, "Cars: %u/20     ", vehicles);
        lcd_puts(line);
        lcd_gotoxy(0, 1);
        if (light <= DARK_THRESHOLD)
            sprintf(line, "LDR : %u%% DARK  ", light);
        else
            sprintf(line, "LDR : %u%%      ", light);
        lcd_puts(line);

        // Serial frame: "vehicles,light\r\n"
        printf("%u,%u\r\n", vehicles, light);

        delay_ms(200);
    }
}
