#include "usart0.h"
#include <avr/io.h>
#include <avr/interrupt.h> 
#include <stdlib.h>   // dtostrf, ltoa



#define RX_BUFFER_SIZE 2048 // puissance de 2 obligatoire pour le masque
#define RX_MASK (RX_BUFFER_SIZE - 1)
char line[RX_BUFFER_SIZE];
volatile char rxBuffer[RX_BUFFER_SIZE];
volatile uint16_t  rxHead = 0;
volatile uint16_t  rxTail = 0;
volatile bool lineReady = false;
 
ISR(USART0_RXC_vect) {
    char c = USART0.RXDATAL;
    uint16_t nextHead = (rxHead + 1) & RX_MASK;
 
    if (nextHead != rxTail) { // only store if space
        rxBuffer[rxHead] = c;
        rxHead = nextHead;
 
        // Only mark line ready on newline
        if (c == '\n' || c == '\r') {
            lineReady = true;
        }
    }
}

bool USART0_readLine(char *dest, uint16_t  maxLen) {
    if (!lineReady) return false;
 
    uint16_t  i = 0;
    bool eolFound = false;
 
    while (rxTail != rxHead && i < maxLen - 1) {
        char c = rxBuffer[rxTail];
        rxTail = (rxTail + 1) & RX_MASK;
 
        if (!eolFound) {
            if (c == '\n' || c == '\r') {
                eolFound = true;  // stop copying to dest but continue advancing tail
            } else {
                dest[i++] = c;
            }
        }
    }
 
    dest[i] = '\0';
    lineReady = false; // clear only after consuming the line fully
    return true;
}

void USART0_init(uint32_t baud) {
  uint16_t baud_setting = (uint16_t)((F_CPU * 64 / (16UL * baud)) + 0.5);
  USART0.BAUD = baud_setting;
  PORTMUX.USARTROUTEA = PORTMUX_USART0_ALT1_gc; // PA4/PA5
  PORTA.DIRSET = PIN4_bm;  // TX
  PORTA.DIRCLR = PIN5_bm;  // RX
  USART0.CTRLB = USART_TXEN_bm | USART_RXEN_bm;
  USART0.CTRLA = USART_RXCIE_bm; // Enable RX interrupt
  sei();
}

void USART0_sendChar(char c) {
  while (!(USART0.STATUS & USART_DREIF_bm));
  USART0.TXDATAL = c;
}

void USART0_sendString(const char* s) {
  while (*s) USART0_sendChar(*s++);
}

int16_t USART0_readChar() {
    if (rxTail == rxHead) return -1;    // vide
    char c = rxBuffer[rxTail];
    rxTail = (rxTail + 1) % RX_BUFFER_SIZE;
    return (uint8_t)c;
}

void USART0_sendFloat(float value, uint8_t width, uint8_t precision) {
  char buf[32];
  dtostrf(value, width, precision, buf);
  USART0_sendString(buf);
}

void USART0_sendInt(int32_t value) {
  char buf[16];
  ltoa(value, buf, 10);
  USART0_sendString(buf);
}
