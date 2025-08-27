#include "SerialBackend.h"

extern SerialBackend SERIAL_USART0;
#include "usart0.h"
#include "GammaParameters.h"

GammaParameters gamma;

void setup() {
  USART0_init(115200);
  
  SERIAL_USART0.sendString("UART ready\r\n");
  gamma.begin();
}

void loop() {
  //gamma.mockData();
  gamma.readAll();
  bool connected = gamma.communicationSCIPI(SERIAL_USART0);
  gamma.updateTTL();
  gamma.pidOven(connected);
  gamma.pidWaterCooling(connected);
  gamma.pidTopMagnet();
  gamma.pidBottomMagnet();
}