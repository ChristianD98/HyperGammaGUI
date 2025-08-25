#include <GammaParameters.h>

GammaParameters gamma;

void setup() {
  Serial.begin(115200);
  while (!Serial);
  //gamma.begin();
}

void loop() {
  //gamma.mockData();
  gamma.communicationSCIPI();
  gamma.updateTTL();
}