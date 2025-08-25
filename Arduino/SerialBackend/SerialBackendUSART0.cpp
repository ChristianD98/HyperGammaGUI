#include "SerialBackend.h"
#include "usart0.h"

// On crée un backend qui redirige vers ton implémentation USART0
SerialBackend SERIAL_USART0 = {
    USART0_readChar,
    USART0_sendChar,
    USART0_sendString
};
