#include "SerialBackend.h"
extern SerialBackend SERIAL_USART0;
#include "usart0.h"
#include "GammaParameters.h"

GammaParameters gamma;

void setup() {
  USART0_init(9600);
  
  SERIAL_USART0.sendString("UART ready\r\n");
  gamma.begin();
}

void loop() {
  //gamma.mockData();
  //gamma.readAll();
  //gamma.ReadMPL115A2();
  //gamma.ReadSHT31();
  //gamma.ReadMCP9600s();
  //gamma.TestMCP23017IO();
  gamma.communicationSCIPI(SERIAL_USART0);
  gamma.updateTTL();
  //gamma.USART0_PrintData();
  //delay(100);
}