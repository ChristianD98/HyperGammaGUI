#ifndef GAMMAPARAMETERS_H
#define GAMMAPARAMETERS_H

#include <avr/io.h>
#include <avr/interrupt.h>
#include "Wire.h"
#include <Adafruit_I2CDevice.h>
#include <Adafruit_I2CRegister.h>
#include "Adafruit_MCP9600.h"
#include <Adafruit_SHT31.h>
#include <Adafruit_MPL115A2.h>
#include <Adafruit_MCP4728.h>
#include <Adafruit_MCP23X17.h>
#include "SerialBackend.h"

#define MultiplexTC 0x71
#define MultiplexIO 0x70

#define AddrSHT31 0x44
#define AddrMPL115A2 0x60
#define AddrMCP9600TC0 0x60  
#define AddrMCP9600TC1 0x67
#define AddrMCP4728 0x60
#define AddrMCP23X17 0x20

#define TCChannels 15

struct TTLTask {
  int pin = 0;
  unsigned long delayStart = 0;
  unsigned long lastChangeTime = 0;
  unsigned long delayDuration = 0;
  unsigned long onDuration = 0;
  unsigned long offDuration = 0;
  int cyclesTotal = 0;
  int cyclesDone = 0;
  int continuousPulse = 0;
  int continuousOn = 0;
  bool isRunning = false;
  bool isOn = false;
  bool hasStarted = false;

  void start(int outputPin, float delayMilis, float onMilis, float offMilis, int numCycles, int cPulse, int cOn) {
    pin = outputPin;
    delayStart = millis();
    delayDuration = delayMilis;
    onDuration = onMilis;
    offDuration = offMilis;
    cyclesTotal = numCycles;
    continuousPulse = cPulse;
    continuousOn = cOn;   
    cyclesDone = 0;
    isRunning = true;
    isOn = false;
    hasStarted = false;
    pinMode(pin, OUTPUT);
    digitalWrite(pin, LOW);
  }

  void update() {
    if (!isRunning) return;

    unsigned long now = millis();

    if (continuousOn) {
      digitalWrite(pin, HIGH);
      return;
    }

    if (!hasStarted) {
      if (now - delayStart >= delayDuration) {
        hasStarted = true;
        lastChangeTime = now;
        digitalWrite(pin, HIGH);
        isOn = true;
      }
    } else {
      if (isOn && ((now - lastChangeTime) >= onDuration)) {
        digitalWrite(pin, LOW);
        isOn = false;
        lastChangeTime = now;
      } else if (!isOn && ((now - lastChangeTime) >= offDuration)) {
        if (!continuousPulse) {
          cyclesDone++;
        }
        if (cyclesDone >= cyclesTotal) {
          isRunning = false;
          digitalWrite(pin, LOW);
        } else {
          digitalWrite(pin, HIGH);
          isOn = true;
          lastChangeTime = now;
        }
      }
    }
  }
};

class GammaParameters {
public:
  float temperature, pressure, humidity;
  float TC[TCChannels];
  int gpio[16];
  float DAC[4];
  float ArduinoPin[8];

  int state_OVEN_FAN1;
  int state_OVEN_FAN2;
  int state_OVEN_FAN3;
  int state_OVEN_FAN4;
  int TTL_OUT1;
  int TTL_OUT2;
  int TTL_IN1;
  int TTL_IN2;
  float TTL_OUT1_delay;
  float TTL_OUT2_delay;
  float TTL_OUT1_ON;
  float TTL_OUT2_ON;
  float TTL_OUT1_OFF;
  float TTL_OUT2_OFF;
  int TTL_OUT1_num;
  int TTL_OUT2_num;
  int TTL_OUT1_continuous_pulse;
  int TTL_OUT2_continuous_pulse;
  int TTL_OUT1_continuous_on;
  int TTL_OUT2_continuous_on;
  float TTL_IN1_delay;
  float TTL_IN2_delay;

  void begin();
  void readAll();

  void setDAC(uint8_t channel, uint16_t value);
  void USART0_PrintData();
  void communicationSCIPI(SerialBackend& io, int serialNum = 0);
  void sendReply(const String& msg, SerialBackend& io);
  void mockData();  // Remplit les tableaux avec des données fictives
  void updateTTL();

  void ReadSHT31();
  void ReadMPL115A2();
  void ReadMCP9600s();
  void TestMCP23017IO();
private:
  Adafruit_SHT31 sht31 = Adafruit_SHT31();
  Adafruit_MPL115A2 mpl = Adafruit_MPL115A2();
  Adafruit_MCP9600 mcp[TCChannels];
  Adafruit_MCP4728 mcpDAC;
  Adafruit_MCP23X17 mcpGPIO;

  TTLTask ttlOut1;
  TTLTask ttlOut2;

  void MultiplexerSelect(uint8_t addr, uint8_t i);
  void MultiplexerDeselect(uint8_t addr);

  void InitSHT31();
  

  void InitMPL115A2();
  

  void InitMCP9600s();
  void SetupMCP9600s();
  

  void InitMCP4782();
  void InitMCP23017();
  void SetMCP23017IO();
  

  void initVars();

  void splitAndExecuteCommands(const String& fullCommand, SerialBackend& io, int serialNum);
  void handleSCPICommand(const String& command, SerialBackend& io, int serialNum);
  void handlePCBCommand(String cmd, SerialBackend& io, int serialNum);
  void handleLaserCommand(String cmd, SerialBackend& io, int serialNum);
  void handleMonitoringCommand(String cmd, SerialBackend& io, int serialNum);
  void handleOvenCommand(String cmd, SerialBackend& io, int serialNum);
  void handleWatercoolingCommand(String cmd, SerialBackend& io, int serialNum);
  void handleMagnetCommand(String cmd, SerialBackend& io, int serialNum);
  void handleTTLCommand(String cmd, SerialBackend& io, int serialNum);
  void handleSafeCommand(String cmd, SerialBackend& io, int serialNum);
  
};

#endif
