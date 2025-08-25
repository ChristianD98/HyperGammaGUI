#pragma once
#include <stdint.h>

void   USART0_init(uint32_t baud);
void   USART0_sendChar(char c);
void   USART0_sendString(const char* s);
int16_t USART0_readChar();

// (optionnel)
void USART0_sendFloat(float value, uint8_t width = 6, uint8_t precision = 2);
void USART0_sendInt(int32_t value);