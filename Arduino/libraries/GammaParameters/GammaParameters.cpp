#include "GammaParameters.h"
#include "SerialBackend.h"
#include "usart0.h"
extern SerialBackend SERIAL_USART0;

void GammaParameters::MultiplexerSelect(uint8_t addr, uint8_t i) {
  if (i > 7) return;
  Wire.beginTransmission(addr);
  Wire.write(1 << i);
  Wire.endTransmission();
}

void GammaParameters::MultiplexerDeselect(uint8_t addr) {
  Wire.beginTransmission(addr);
  Wire.write(0);
  Wire.endTransmission();
}

void GammaParameters::initVars() {
  temperature = pressure = humidity = 0;
  for (int i = 0; i < TCChannels; i++) TC[i] = 0;
}

void GammaParameters::begin() {
  initVars();
  Wire.begin();
  //Wire.setClock(400000);
  delay(50);

  InitATMEGA4809();
  InitMPL115A2();
  InitSHT31();
  InitMCP9600s();
  SetupMCP9600s();
  InitMCP4782();
  InitMCP23017();
  SetMCP23017IO();

  setDAC(0, 0);
  setDAC(1, 0);
  setDAC(2, 0);
  setDAC(3, 0);
}

void GammaParameters::readAll() {
  ReadMPL115A2();
  ReadSHT31();
  ReadMCP9600s();
  ReadCurrent();
}

void GammaParameters::InitSHT31() {
  MultiplexerDeselect(MultiplexTC);
  MultiplexerSelect(MultiplexIO, 0);
  if (!sht31.begin(AddrSHT31)) {
    //Serial.println("Couldn't find SHT31 sensor.");
  }
}

void GammaParameters::ReadSHT31() {
  MultiplexerDeselect(MultiplexTC);
  MultiplexerSelect(MultiplexIO, 0);
  temperature = sht31.readTemperature();
  humidity = sht31.readHumidity();
}

void GammaParameters::InitMPL115A2() {
  MultiplexerDeselect(MultiplexTC);
  MultiplexerSelect(MultiplexIO, 1);
  if (!mpl.begin(AddrMPL115A2)) {
    //Serial.println("Couldn't find MPL115A2 sensor.");
  }
}

void GammaParameters::ReadMPL115A2() {
  MultiplexerDeselect(MultiplexTC);
  MultiplexerSelect(MultiplexIO, 1);
  pressure = mpl.getPressure() * 10;
}

void GammaParameters::InitMCP9600s() {
  MultiplexerDeselect(MultiplexIO);
  for (int i = 0; i < TCChannels ; i++) {
    MultiplexerSelect(MultiplexTC, i % 8);
    if (!mcp[i].begin(i < 8 ? AddrMCP9600TC0 : AddrMCP9600TC1)) {
      //Serial.println("Sensor TC not found. Check wiring channel " + String(i));
    }
  }
}

void GammaParameters::SetupMCP9600s() {
  MultiplexerDeselect(MultiplexIO);
  for (int i = 0; i < TCChannels ; i++) {
    MultiplexerSelect(MultiplexTC, i % 8);
    mcp[i].setAmbientResolution(RES_ZERO_POINT_0625);
    mcp[i].setADCresolution(MCP9600_ADCRESOLUTION_18);
    mcp[i].setThermocoupleType(MCP9600_TYPE_K);
    mcp[i].setFilterCoefficient(3);
    mcp[i].setAlertTemperature(1, 30);
    mcp[i].configureAlert(1, true, true);
    mcp[i].enable(true);
  }
}

void GammaParameters::ReadMCP9600s() {
  MultiplexerDeselect(MultiplexIO);
  for (int i = 0; i < TCChannels ; i++) {
    MultiplexerSelect(MultiplexTC, i % 8);
    TC[i] = mcp[i].readThermocouple();
  }
}

void GammaParameters::InitMCP4782() {
  MultiplexerDeselect(MultiplexTC);
  MultiplexerSelect(MultiplexIO, 0);
  if (!mcpDAC.begin(AddrMCP4728)) {
    SERIAL_USART0.sendString("Couldn't find MCP4728 sensor.");
  }
}

void GammaParameters::setDAC(uint8_t channel, uint16_t value) {
  MultiplexerDeselect(MultiplexTC);
  MultiplexerSelect(MultiplexIO, 0);
  mcpDAC.setChannelValue(channel, value);
  DAC[channel] = value;
}

void GammaParameters::InitMCP23017() {
  MultiplexerDeselect(MultiplexTC);
  MultiplexerSelect(MultiplexIO, 0);
  if (!mcpGPIO.begin_I2C(AddrMCP23X17)) {
    
    SERIAL_USART0.sendString("Couldn't find MCP23017 sensor.");
  }
}

void GammaParameters::InitATMEGA4809() {
  

  PORTF.DIRSET = PIN4_bm; // PF4 as output 
  PORTF.OUTSET = PIN4_bm; // PF4 low 
  PORTA.DIRSET = PIN1_bm; // PA1 as output 
  PORTA.OUTSET = PIN1_bm; // PA1 low

  // Arduino pin 20 → PA6
  PORTA.DIRCLR = PIN6_bm;  // PA6 as input

  // Arduino pin 21 → PA7
  PORTA.DIRCLR = PIN7_bm;  // PA7 as input

  // Arduino pin 22 → PB0
  PORTB.DIRCLR = PIN0_bm;  // PB0 as input

  // Arduino pin 23 → PB1
  PORTB.DIRCLR = PIN1_bm;  // PB1 as input

  // Arduino pin 33 → PC1
  PORTC.DIRCLR = PIN1_bm;  // PC1 as input  
  
}


//INPUT, OUTPUT, or INPUT_PULLUP
void GammaParameters::SetMCP23017IO() {
  MultiplexerDeselect(MultiplexTC);
  MultiplexerSelect(MultiplexIO, 0);
  mcpGPIO.pinMode(0, OUTPUT); //SSR OVEN PUMP
  mcpGPIO.pinMode(1, OUTPUT);  //SSR OVEN HEATER
  mcpGPIO.pinMode(2, OUTPUT);  //Safety OUT0
  mcpGPIO.pinMode(3, OUTPUT);  //Safety OUT1
  mcpGPIO.pinMode(4, INPUT_PULLUP);  //INTERLOCK0
  mcpGPIO.pinMode(5, INPUT_PULLUP);  //INTERLOCK1
  mcpGPIO.pinMode(6, INPUT_PULLUP);  //INTERLOCK2
  mcpGPIO.pinMode(7, INPUT_PULLUP);  //INTERLOCK3
  mcpGPIO.pinMode(8, OUTPUT);   //SSR MAGNET TOP HEATER
  mcpGPIO.pinMode(9, OUTPUT);   //SSR MAGNET BOTTOM HEATER
  mcpGPIO.pinMode(10, INPUT);  //LASER LDR IN
  mcpGPIO.pinMode(11, OUTPUT);  //LASER SHUTTER OUT
  mcpGPIO.pinMode(12, INPUT);  //SPARE0
  mcpGPIO.pinMode(13, INPUT);  //SPARE1
  mcpGPIO.pinMode(14, INPUT);  //SPARE2
  mcpGPIO.pinMode(15, INPUT);  //SPARE3
  
  mcpGPIO.digitalWrite(0, LOW);
  mcpGPIO.digitalWrite(1, LOW);
  mcpGPIO.digitalWrite(2, LOW);
  mcpGPIO.digitalWrite(3, LOW);

  mcpGPIO.digitalWrite(8, LOW);
  mcpGPIO.digitalWrite(9, LOW);

  mcpGPIO.digitalWrite(11, LOW);

  }

 int GammaParameters::ReadMCP23017IO(int pin) {
  MultiplexerDeselect(MultiplexTC);
  MultiplexerSelect(MultiplexIO, 0);
  return mcpGPIO.digitalRead(pin);
}

void GammaParameters::WriteMCP23017IO(int pin, int state) {
  MultiplexerDeselect(MultiplexTC);
  MultiplexerSelect(MultiplexIO, 0);
  mcpGPIO.digitalWrite(pin, state);
}

void GammaParameters::ReadCurrent() {
  V_WCF = 5.0 * analogRead(20) / 4095.0;
  I_WCF = 10 * V_WCF - 25;
  V_WCP = 5.0 * analogRead(21) / 4095.0;
  I_WCP = 10 * V_WCP - 25;
  V_LF = 5.0 * analogRead(22) / 4095.0;
  I_LF = 10 * V_LF - 25;
  V_LP = 5.0 * analogRead(23) / 4095.0;
  I_LP = 10 * V_LP - 25;
}

void GammaParameters::USART0_PrintData() {
  USART0_sendString("Temperature: ");
  USART0_sendFloat(temperature, 6, 2);
  USART0_sendString(" C, ");
  
  USART0_sendString("Pressure: ");    
  USART0_sendFloat(pressure, 6, 2);    
  USART0_sendString(" mBar, ");
  
  USART0_sendString("Humidity: ");    
  USART0_sendFloat(humidity, 6, 2);    
  USART0_sendString(" %, ");
  
  
  for (int i = 0; i < TCChannels; i++) {
    USART0_sendString("TC");
    USART0_sendInt(i);
    USART0_sendString( ": ");
    USART0_sendFloat(TC[i],6,2);
    USART0_sendString(" C, ");
  }
  USART0_sendString("GPIO15: ");
  USART0_sendInt(gpio[15]);
  USART0_sendString(" , ");
  USART0_sendString("\r\n");
 
  
}

bool GammaParameters::communicationSCIPI(SerialBackend& io, int serialNum) {
    static String buffer;
    int16_t c;
    bool received = false;  // <-- pour suivre si on reçoit quelque chose

    while ((c = io.readChar()) >= 0) {
        received = true;  // on a lu au moins un caractère

        if (c == '\n' || c == '\r') {
            if (buffer.length() > 0) {
                buffer.trim();
                buffer.toUpperCase();
                splitAndExecuteCommands(buffer, io, serialNum);
                buffer = "";
            }
        } else {
            buffer += (char)c;
        }
    }
    return received;
}

void GammaParameters::splitAndExecuteCommands(const String& fullCommand, SerialBackend& io, int serialNum) {
  int start = 0;
  int end = fullCommand.indexOf(';');

  while (end != -1) {
    String command = fullCommand.substring(start, end);
    command.trim();
    if (command.length() > 0) {
      handleSCPICommand(command, io, serialNum);   // <-- ajoute io
    }
    start = end + 1;
    end = fullCommand.indexOf(';', start);
  }

  String lastCommand = fullCommand.substring(start);
  lastCommand.trim();
  if (lastCommand.length() > 0) {
    handleSCPICommand(lastCommand, io, serialNum); // <-- ajoute io
  }

  // Remplace l'ancien Serial.print("\n");
  io.sendString("\n");
}

void GammaParameters::sendReply(const String& msg, SerialBackend& io) {
    io.sendString(msg.c_str());
    io.sendChar(';'); // Séparateur SCPI
}

void GammaParameters::handleSCPICommand(const String& command, SerialBackend& io, int serialNum) {
  int firstColon = command.indexOf(':');
  String rootCmd = firstColon != -1 ? command.substring(0, firstColon) : command;
  String subCmd = firstColon != -1 ? command.substring(firstColon + 1) : "";

  if (rootCmd == "PCB")          handlePCBCommand(subCmd, io, serialNum);
  else if (rootCmd == "LAS")     handleLaserCommand(subCmd, io, serialNum);
  else if (rootCmd == "MONITOR") handleMonitoringCommand(subCmd, io, serialNum);
  else if (rootCmd == "OVEN")    handleOvenCommand(subCmd, io, serialNum);
  else if (rootCmd == "WTCOOL")  handleWatercoolingCommand(subCmd, io, serialNum);
  else if (rootCmd == "MGNT")    handleMagnetCommand(subCmd, io, serialNum);
  else if (rootCmd == "TTL")     handleTTLCommand(subCmd, io, serialNum);
  else if (rootCmd == "SAFE")    handleSafeCommand(subCmd, io, serialNum);
  else if (command == "SYST:ERR?" || rootCmd == "SYST") sendReply("0,No error", io);
  else sendReply("ERR,Unknown command: " + command, io);

}

// ========================================================= HANDLERS =======================================================

// ########################################################## PCB #########################################################
void GammaParameters::handlePCBCommand(String cmd, SerialBackend& io, int serialNum) {
  cmd.trim();
  cmd.toUpperCase();

  // ----- GET COMMANDS -----
  if (cmd == "TEMP?") sendReply(String(temperature), io);
  else if (cmd == "PRESS?") sendReply(String(pressure), io);
  else if (cmd == "HUMI?") sendReply(String(humidity), io);

  // ----- UNKNOWN -----
  else sendReply("ERR,Unknown PCB command: " + cmd, io);
}



// ########################################################## LASER #########################################################
void GammaParameters::handleLaserCommand(String cmd, SerialBackend& io, int serialNum) {
  cmd.trim();
  cmd.toUpperCase();

  uint16_t value = analogRead(33);
  float voltage = (value / 1024.0) * 5.0;
  // ----- GET COMMANDS -----
  if (cmd == "FAN?") sendReply(String(DAC[1]), io);
  else if (cmd == "PELT?") sendReply(String(DAC[0]), io);
  else if (cmd == "IFAN?") sendReply(String(I_LF), io);
  else if (cmd == "IPELT?") sendReply(String(I_LP), io);
  //else if (cmd == "PT100?") sendReply(String(analogRead(33)), io);
  else if (cmd == "PT100?") sendReply(String(voltage), io);


  // ----- SET COMMANDS -----
  else if (cmd.startsWith("FAN ")) setDAC(MCP4728_CHANNEL_B, cmd.substring(4).toInt());
  else if (cmd.startsWith("PELT ")) setDAC(MCP4728_CHANNEL_A, cmd.substring(5).toInt());

  // ----- UNKNOWN -----
  else sendReply("ERR,Unknown LAS command: " + cmd, io);
}

// ######################################################## MONITOR #########################################################
void GammaParameters::handleMonitoringCommand(String cmd, SerialBackend& io, int serialNum) {
  cmd.trim();
  cmd.toUpperCase();

  // GET COMMANDS
  if (cmd == "TC1?") sendReply(String(TC[0]), io);
  else if (cmd == "TC2?") sendReply(String(TC[1]), io);
  else if (cmd == "TC3?") sendReply(String(TC[2]), io);
  else if (cmd == "TC4?") sendReply(String(TC[3]), io);
  else if (cmd == "TC5?") sendReply(String(TC[4]), io);
  else if (cmd == "TC6?") sendReply(String(TC[5]), io);
  else if (cmd == "TC7?") sendReply(String(TC[6]), io);
  else if (cmd == "TC8?") sendReply(String(TC[7]), io);

  // UNKNOWN
  else sendReply("ERR,Unknown MONITOR command: " + cmd, io);
}

// ########################################################## OVEN ##########################################################
void GammaParameters::handleOvenCommand(String cmd, SerialBackend& io, int serialNum){
  cmd.trim();
  cmd.toUpperCase();

  // GET COMMANDS
  if (cmd == "HTP?") sendReply(String(ReadMCP23017IO(0)), io);        // HEATER PUMP
  else if (cmd == "HT?") sendReply(String(ReadMCP23017IO(1)), io);    // HEATER
  else if (cmd == "TC1?") sendReply(String(TC[8]), io);     // THERMOCOUPLE

  // SET COMMANDS (en retirant les 4 premiers caractères, ex. "HTP 1" → value = substring(4))
  else if (cmd.startsWith("HTP ")) WriteMCP23017IO(0, cmd.substring(4).toInt()); // GPIO0 (HEATER PUMP)
  else if (cmd.startsWith("HT ")) WriteMCP23017IO(1, cmd.substring(3).toInt()); // GPIO1 (HEATER)
  else if (cmd.startsWith("TC1 ")) ovenSetpoint = cmd.substring(4).toFloat(); //TC[8] = cmd.substring(4).toFloat();

  // UNKNOWN
  else sendReply("ERR,Unknown OVEN command: " + cmd, io);
}

// ###################################################### WATER COOLING #####################################################
void GammaParameters::handleWatercoolingCommand(String cmd, SerialBackend& io, int serialNum) {
  cmd.trim();
  cmd.toUpperCase();

  // GET COMMANDS
  if (cmd == "TC1?") sendReply(String(TC[13]), io);
  else if (cmd == "TC2?") sendReply(String(TC[14]), io);
  else if (cmd == "PELT?") sendReply(String(DAC[3]), io);
  else if (cmd == "FAN?") sendReply(String(DAC[2]), io);
  else if (cmd == "IPELT?") sendReply(String(V_WCP), io);
  else if (cmd == "IFAN?") sendReply(String(V_WCF), io);

  // SET COMMANDS
  else if (cmd.startsWith("TC1 ")) wtcoolSetpoint = cmd.substring(4).toFloat();
  else if (cmd.startsWith("PELT ")) setDAC(MCP4728_CHANNEL_D, cmd.substring(5).toInt());
  else if (cmd.startsWith("FAN ")) setDAC(MCP4728_CHANNEL_C, cmd.substring(4).toInt());

  // UNKNOWN
  else sendReply("ERR,Unknown WTCOOL command: " + cmd, io);
}

// ######################################################### MAGNET #########################################################
void GammaParameters::handleMagnetCommand(String cmd, SerialBackend& io, int serialNum) {
  cmd.trim();
  cmd.toUpperCase();

  // GET COMMANDS
  if (cmd == "HT1?") sendReply(String(ReadMCP23017IO(8)), io);
  else if (cmd == "HT2?") sendReply(String(ReadMCP23017IO(9)), io);
  else if (cmd == "TC1?") sendReply(String(TC[9]), io);
  else if (cmd == "TC2?") sendReply(String(TC[10]), io);
  else if (cmd == "TC3?") sendReply(String(TC[11]), io);
  else if (cmd == "TC4?") sendReply(String(TC[12]), io);

  // SET COMMANDS
  else if (cmd.startsWith("HT1 ")) WriteMCP23017IO(8, cmd.substring(4).toInt());
  else if (cmd.startsWith("HT2 ")) WriteMCP23017IO(9, cmd.substring(4).toInt());
  else if (cmd.startsWith("TC1 ")) magnetTopSetpoint = cmd.substring(4).toFloat();
  else if (cmd.startsWith("TC2 ")) magnetTopSetpoint = cmd.substring(4).toFloat();
  else if (cmd.startsWith("TC3 ")) magnetBottomSetpoint = cmd.substring(4).toFloat();
  else if (cmd.startsWith("TC4 ")) magnetBottomSetpoint = cmd.substring(4).toFloat();

  // UNKNOWN
  else sendReply("ERR,Unknown MGNT command: " + cmd, io);
}

// ########################################################## TTL ###########################################################
void GammaParameters::handleTTLCommand(String cmd, SerialBackend& io, int serialNum) {
  int colon = cmd.indexOf(':');
  String type = colon != -1 ? cmd.substring(0, colon) : cmd;
  String sub = colon != -1 ? cmd.substring(colon + 1) : "";
  type.trim(); sub.trim(); type.toUpperCase(); sub.toUpperCase();

  // GET COMMANDS
  if (type == "OUT1?") sendReply(String(digitalRead(21)), io); // correct this - change to output
  else if (type == "OUT2?") sendReply(String(digitalRead(14)), io);// correct this - change to output
  else if (type == "IN1?")  sendReply(String(digitalRead(22)), io);
  else if (type == "IN2?")  sendReply(String(digitalRead(30)), io);
  else if ((type == "OUT1") && (sub == "DELAY?")) sendReply(String(TTL_OUT1_delay), io);
  else if ((type == "OUT2") && (sub == "DELAY?")) sendReply(String(TTL_OUT2_delay), io);
  else if ((type == "OUT1") && (sub == "ON?")) sendReply(String(TTL_OUT1_ON), io);
  else if ((type == "OUT2") && (sub == "ON?")) sendReply(String(TTL_OUT2_ON), io);
  else if ((type == "OUT1") && (sub == "OFF?")) sendReply(String(TTL_OUT1_OFF), io);
  else if ((type == "OUT2") && (sub == "OFF?")) sendReply(String(TTL_OUT2_OFF), io);
  else if ((type == "OUT1") && (sub == "NUM?")) sendReply(String(TTL_OUT1_num), io);
  else if ((type == "OUT2") && (sub == "NUM?")) sendReply(String(TTL_OUT2_num), io);
  else if ((type == "OUT1") && (sub == "CPULSE?")) sendReply(String(TTL_OUT1_continuous_pulse), io);
  else if ((type == "OUT2") && (sub == "CPULSE?")) sendReply(String(TTL_OUT2_continuous_pulse), io);
  else if ((type == "OUT1") && (sub == "CON?")) sendReply(String(TTL_OUT1_continuous_on), io);
  else if ((type == "OUT2") && (sub == "CON?")) sendReply(String(TTL_OUT2_continuous_on), io);
  else if ((type == "IN1") && (sub == "DELAY?")) sendReply(String(TTL_IN1_delay), io);
  else if ((type == "IN2") && (sub == "DELAY?")) sendReply(String(TTL_IN2_delay), io);

  // SET COMMANDS
  else if ((type == "OUT1") && (sub.startsWith("DELAY "))) TTL_OUT1_delay = sub.substring(6).toFloat();
  else if ((type == "OUT2") && (sub.startsWith("DELAY "))) TTL_OUT2_delay = sub.substring(6).toFloat();
  else if ((type == "OUT1") && (sub.startsWith("ON "))) TTL_OUT1_ON = sub.substring(3).toFloat();
  else if ((type == "OUT2") && (sub.startsWith("ON "))) TTL_OUT2_ON = sub.substring(3).toFloat();
  else if ((type == "OUT1") && (sub.startsWith("OFF "))) TTL_OUT1_OFF = sub.substring(4).toFloat();
  else if ((type == "OUT2") && (sub.startsWith("OFF "))) TTL_OUT2_OFF = sub.substring(4).toFloat();
  else if ((type == "OUT1") && (sub.startsWith("NUM "))) TTL_OUT1_num = sub.substring(4).toInt();
  else if ((type == "OUT2") && (sub.startsWith("NUM "))) TTL_OUT2_num = sub.substring(4).toInt();
  else if ((type == "OUT1") && (sub.startsWith("CPULSE "))) TTL_OUT1_continuous_pulse = sub.substring(7).toInt();
  else if ((type == "OUT2") && (sub.startsWith("CPULSE "))) TTL_OUT2_continuous_pulse = sub.substring(7).toInt();
  else if ((type == "OUT1") && (sub.startsWith("CON "))) TTL_OUT1_continuous_on = sub.substring(4).toInt();
  else if ((type == "OUT2") && (sub.startsWith("CON "))) TTL_OUT2_continuous_on = sub.substring(4).toInt();
  else if ((type == "IN1") && (sub.startsWith("DELAY "))) TTL_IN1_delay = sub.substring(6).toFloat();
  else if ((type == "IN2") && (sub.startsWith("DELAY "))) TTL_IN2_delay = sub.substring(6).toFloat();
  else if ((type == "OUT1") && (sub == "ENABLE 1")) ttlOut1.start(21, TTL_OUT1_delay, TTL_OUT1_ON, TTL_OUT1_OFF, TTL_OUT1_num, TTL_OUT1_continuous_pulse, TTL_OUT1_continuous_on);
  else if ((type == "OUT2") && (sub == "ENABLE 1")) ttlOut2.start(14, TTL_OUT2_delay, TTL_OUT2_ON, TTL_OUT2_OFF, TTL_OUT2_num, TTL_OUT2_continuous_pulse, TTL_OUT2_continuous_on);

  // UNKNOWN COMMAND
  else sendReply("ERR,Unknown TTL command: " + cmd, io);
}

// ########################################################## SAFE ##########################################################
void GammaParameters::handleSafeCommand(String cmd, SerialBackend& io, int serialNum) {
  cmd.trim();
  cmd.toUpperCase();

  // GET COMMANDS
  if (cmd == "LIGHT1?") sendReply(String(ReadMCP23017IO(2)), io); 
  else if (cmd == "LIGHT2?") sendReply(String(ReadMCP23017IO(3)), io);
  else if (cmd == "INTLCK1?") sendReply(String(ReadMCP23017IO(4)), io);
  else if (cmd == "INTLCK2?") sendReply(String(ReadMCP23017IO(5)), io);
  else if (cmd == "INTLCK3?") sendReply(String(ReadMCP23017IO(6)), io);
  else if (cmd == "INTLCK4?") sendReply(String(ReadMCP23017IO(7)), io);

  // SET COMMANDS
  else if (cmd.startsWith("LIGHT1 ")) WriteMCP23017IO(2, cmd.substring(7).toInt());
  else if (cmd.startsWith("LIGHT2 ")) WriteMCP23017IO(3, cmd.substring(7).toInt());
  else if (cmd.startsWith("INTLCK1 ")) WriteMCP23017IO(4, cmd.substring(8).toInt());
  else if (cmd.startsWith("INTLCK2 ")) WriteMCP23017IO(5, cmd.substring(8).toInt());
  else if (cmd.startsWith("INTLCK3 ")) WriteMCP23017IO(6, cmd.substring(8).toInt());
  else if (cmd.startsWith("INTLCK4 ")) WriteMCP23017IO(7, cmd.substring(8).toInt());

  // UNKNOWN COMMAND
  else sendReply("ERR,Unknown SAFE command: " + cmd, io);
}

void GammaParameters::updateTTL() {
  ttlOut1.update();
  ttlOut2.update();
}

void GammaParameters::mockData() {
  temperature = 21.5 + random(-10, 10) * 0.1;
  pressure = 1013.25 + random(-20, 20) * 0.1;
  humidity = 45.0 + random(-20, 20) * 0.1;

  for (int i = 0; i < TCChannels; i++) {
    TC[i] = 50 + i + random(-5, 5) * 0.1;
  }

  for (int i = 2; i < 4; i++) {
    DAC[i] = 20 + i * 100;
  }
}

// ######################################################## PID OVEN ##########################################################
void GammaParameters::pidOven(bool connected) {
  if (!connected) {
    WriteMCP23017IO(1, 0); // Turn off heater
    return;
  }
  unsigned long now = millis();
  if ((now - lastPidMs) >= pidPeriodMs) {
    lastPidMs += pidPeriodMs;
    ReadMCP9600s();
    if (TC[8] < ovenSetpoint) {
      WriteMCP23017IO(1, 1); // Turn on heater
    } else {
      WriteMCP23017IO(1, 0); // Turn off heater
    }
  }
}
// ################################################### PID WATER COOLING ######################################################
void GammaParameters::pidWaterCooling(bool connected) {
  if (isnan(wtcoolSetpoint)){
    setDAC(MCP4728_CHANNEL_D, 0);
    return;
  }
  if (!connected) {
    setDAC(MCP4728_CHANNEL_D, 0);
    return;
  }

  unsigned long now = millis();
  if ((now - lastPidMs) >= pidPeriodMs) {
    lastPidMs += pidPeriodMs;
    float dt = pidPeriodMs * 0.001f;
    ReadMCP9600s();
    float err = TC[13] - wtcoolSetpoint;
    float cmd = kp_wtcool * err + kd_wtcool * (err - lastErr_wtcool)/dt + ki_wtcool * errSum_wtcool * dt;
    lastErr_wtcool = err;
    errSum_wtcool += err;

    if (cmd > 4095) cmd = 4095;
    if (cmd < 0) cmd = 0;

    setDAC(MCP4728_CHANNEL_D, (uint16_t)cmd);
  }
}

// ####################################################### PID MAGNET #######################################################
void GammaParameters::pidTopMagnet() {
  unsigned long now = millis();
  if ((now - lastPidMs) >= pidPeriodMs) {
    lastPidMs += pidPeriodMs;
    ReadMCP9600s();
    if ((TC[9] - TC[10]) > ErrorThreshold) {
      WriteMCP23017IO(8, 0);  // Turn off heater
      return;
    }
    if (TC[9] < magnetTopSetpoint) {
      WriteMCP23017IO(8, 1); // Turn on heater
    } else {
      WriteMCP23017IO(8, 0); // Turn off heater
    }
  }
}

void GammaParameters::pidBottomMagnet() {
  unsigned long now = millis();
  if ((now - lastPidMs) >= pidPeriodMs) {
    lastPidMs += pidPeriodMs;
    ReadMCP9600s();
    if ((TC[11] - TC[12]) > ErrorThreshold) {
      WriteMCP23017IO(8, 0);  // Turn off heater
      return;
    }
    if (TC[11] < magnetTopSetpoint) {
      WriteMCP23017IO(9, 1); // Turn on heater
    } else {
      WriteMCP23017IO(9, 0); // Turn off heater
    }
  }
}

