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
#include <math.h>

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

  float V_WCF, V_WCP, V_LF, V_LP;
  float I_WCF, I_WCP, I_LF, I_LP;

  float ovenSetpoint;

  // Water cooling PID variables
  float wtcoolSetpoint = NAN;
  float kp_wtcool = 1.0;
  float kd_wtcool = 0.0;
  float ki_wtcool = 0.0;
  float lastErr_wtcool = 0.0;
  float errSum_wtcool = 0.0;

  // Magnet PID variables
  float magnetTopSetpoint = 30.0;
  float magnetBottomSetpoint = 30.0;
  float ErrorThreshold = 2.0; // Max allowed difference between TC1 and TC2/TC3 and TC4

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
  bool communicationSCIPI(SerialBackend& io, int serialNum = 0);
  void sendReply(const String& msg, SerialBackend& io);
  void mockData();  // Remplit les tableaux avec des données fictives
  void updateTTL();

  void ReadSHT31();
  void ReadMPL115A2();
  void ReadMCP9600s();
  void ReadCurrent();

  void pidOven(bool connected);
  void pidWaterCooling(bool connected);
  void pidTopMagnet();
  void pidBottomMagnet();

private:
  unsigned long lastPidMs = 0;
  const unsigned long pidPeriodMs = 100;  // 100 ms

  Adafruit_SHT31 sht31 = Adafruit_SHT31();
  Adafruit_MPL115A2 mpl = Adafruit_MPL115A2();
  Adafruit_MCP9600 mcp[TCChannels];
  Adafruit_MCP4728 mcpDAC;
  Adafruit_MCP23X17 mcpGPIO;

  TTLTask ttlOut1;
  TTLTask ttlOut2;

  void MultiplexerSelect(uint8_t addr, uint8_t i);
  void MultiplexerDeselect(uint8_t addr);

  void InitATMEGA4809();
  void InitSHT31();
  

  void InitMPL115A2();
  

  void InitMCP9600s();
  void SetupMCP9600s();
  

  void InitMCP4782();
  void InitMCP23017();
  void SetMCP23017IO();
  int ReadMCP23017IO(int pin);
  void WriteMCP23017IO(int pin, int state);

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
