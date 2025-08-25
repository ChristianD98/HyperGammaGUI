#include "usart0.h"
#include <avr/io.h>
#include <stdlib.h>   // dtostrf, ltoa

void USART0_init(uint32_t baud) {
  uint16_t baud_setting = (uint16_t)((F_CPU * 64 / (16UL * baud)) + 0.5);
  USART0.BAUD = baud_setting;
  PORTMUX.USARTROUTEA = PORTMUX_USART0_ALT1_gc; // PA4/PA5
  PORTA.DIRSET = PIN4_bm;  // TX
  PORTA.DIRCLR = PIN5_bm;  // RX
  USART0.CTRLB = USART_TXEN_bm | USART_RXEN_bm;
}

void USART0_sendChar(char c) {
  while (!(USART0.STATUS & USART_DREIF_bm));
  USART0.TXDATAL = c;
}

void USART0_sendString(const char* s) {
  while (*s) USART0_sendChar(*s++);
}

int16_t USART0_readChar() {
  if (USART0.STATUS & USART_RXCIF_bm) return USART0.RXDATAL;
  return -1;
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
