#include "GammaParameters.h"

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
  InitMPL115A2();
  InitSHT31();
  InitMCP9600s();
  //SetupMCP9600s();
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
  TestMCP23017IO();
}

void GammaParameters::InitSHT31() {
  MultiplexerDeselect(MultiplexTC);
  MultiplexerSelect(MultiplexIO, 0);
  if (!sht31.begin(AddrSHT31)) {
    Serial.println("Couldn't find SHT31 sensor.");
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
    Serial.println("Couldn't find MPL115A2 sensor.");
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
      Serial.println("Sensor TC not found. Check wiring channel " + String(i));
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
    Serial.println("Couldn't find MCP4728 sensor.");
  }
}

void GammaParameters::setDAC(uint8_t channel, uint16_t value) {
  MultiplexerDeselect(MultiplexTC);
  MultiplexerSelect(MultiplexIO, 0);
  mcpDAC.setChannelValue(channel, value);
}

void GammaParameters::InitMCP23017() {
  MultiplexerDeselect(MultiplexTC);
  MultiplexerSelect(MultiplexIO, 0);
  if (!mcpGPIO.begin_I2C(AddrMCP23X17)) {
    Serial.println("Couldn't find MCP23017 sensor.");
  }
}

void GammaParameters::SetMCP23017IO() {
  MultiplexerDeselect(MultiplexTC);
  MultiplexerSelect(MultiplexIO, 0);
  mcpGPIO.pinMode(4, OUTPUT);
  mcpGPIO.pinMode(15, INPUT_PULLUP);
}

void GammaParameters::TestMCP23017IO() {
  MultiplexerDeselect(MultiplexTC);
  MultiplexerSelect(MultiplexIO, 0);
  gpio[15] = mcpGPIO.digitalRead(15);
  mcpGPIO.digitalWrite(14, LOW);
}

void GammaParameters::serialPrint() {
  Serial.print("Temperature: "); Serial.print(temperature); Serial.print(" C, ");
  Serial.print("Pressure: "); Serial.print(pressure); Serial.print(" mBar, ");
  Serial.print("Humidity: "); Serial.print(humidity); Serial.print(" %, ");
  for (int i = 0; i < TCChannels; i++) {
    Serial.print("TC" + String(i) + ": "); Serial.print(TC[i]); Serial.print(" C, ");
  }
  Serial.print("GPIO15: "); Serial.print(gpio[15]); Serial.println();
}

void GammaParameters::communicationSCIPI() {
  static String buffer = "";
  while (Serial.available()) {
    char c = Serial.read();
    if (c == '\n') {
      buffer.trim();
      buffer.toUpperCase();
      splitAndExecuteCommands(buffer, 0);
      buffer = "";
    } else {
      buffer += c;
    }
  }
}

void GammaParameters::splitAndExecuteCommands(String fullCommand, int serialNum) {
  int start = 0;
  int end = fullCommand.indexOf(';');

  while (end != -1) {
    String command = fullCommand.substring(start, end);
    command.trim();
    if (command.length() > 0) {
      handleSCPICommand(command, serialNum);
    }
    start = end + 1;
    end = fullCommand.indexOf(';', start);
  }

  String lastCommand = fullCommand.substring(start);
  lastCommand.trim();
  if (lastCommand.length() > 0) {
    handleSCPICommand(lastCommand, serialNum);
  }
  Serial.print("\n");
}

void GammaParameters::sendReply(String msg, int serialNum) {
  if (serialNum == 0)
  {
    Serial.print(msg);
    Serial.print(';');
  }
  else
  {
    Serial1.print(msg);
    Serial1.print(';');
  }
}

void GammaParameters::handleSCPICommand(String command, int serialNum) {
  int firstColon = command.indexOf(':');
  String rootCmd = firstColon != -1 ? command.substring(0, firstColon) : command;
  String subCmd = firstColon != -1 ? command.substring(firstColon + 1) : "";

  if (rootCmd == "LAS") handleLaserCommand(subCmd, serialNum);
  else if (rootCmd == "MONITOR") handleMonitoringCommand(subCmd, serialNum);
  else if (rootCmd == "OVEN") handleOvenCommand(subCmd, serialNum);
  else if (rootCmd == "WTCOOL") handleWatercoolingCommand(subCmd, serialNum);
  else if (rootCmd == "MGNT") handleMagnetCommand(subCmd, serialNum);
  else if (rootCmd == "TTL") handleTTLCommand(subCmd, serialNum);
  else if (rootCmd == "SAFE") handleSafeCommand(subCmd, serialNum);
  else if (command == "SYST:ERR?" || rootCmd == "SYST") sendReply("0,No error", serialNum);
  else sendReply("ERR,Unknown command: " + command, serialNum);
}

// ========================================================= HANDLERS =======================================================

// ########################################################## LASER #########################################################
void GammaParameters::handleLaserCommand(String cmd, int serialNum) {
  cmd.trim();
  cmd.toUpperCase();

  // ----- GET COMMANDS -----
  if (cmd == "FAN1?") sendReply(String(DAC[1]), serialNum);
  else if (cmd == "FAN2?") sendReply(String(DAC[1]), serialNum);
  else if (cmd == "PELT?") sendReply(String(DAC[0]), serialNum);
  else if (cmd == "TC1?") sendReply(String(ArduinoPin[7]), serialNum);

  // ----- SET COMMANDS -----
  else if (cmd.startsWith("FAN1 ")) DAC[1] = cmd.substring(5).toInt();
  else if (cmd.startsWith("FAN2 ")) DAC[1] = cmd.substring(5).toInt();
  else if (cmd.startsWith("PELT ")) DAC[0] = cmd.substring(5).toFloat();

  // ----- UNKNOWN -----
  else sendReply("ERR,Unknown LAS command: " + cmd, serialNum);
}

// ######################################################## MONITOR #########################################################
void GammaParameters::handleMonitoringCommand(String cmd, int serialNum) {
  cmd.trim();
  cmd.toUpperCase();

  // GET COMMANDS
  if (cmd == "TC1?") sendReply(String(TC[0]), serialNum);
  else if (cmd == "TC2?") sendReply(String(TC[1]), serialNum);
  else if (cmd == "TC3?") sendReply(String(TC[2]), serialNum);
  else if (cmd == "TC4?") sendReply(String(TC[3]), serialNum);
  else if (cmd == "TC5?") sendReply(String(TC[4]), serialNum);
  else if (cmd == "TC6?") sendReply(String(TC[5]), serialNum);
  else if (cmd == "TC7?") sendReply(String(TC[6]), serialNum);
  else if (cmd == "TC8?") sendReply(String(TC[7]), serialNum);

  // UNKNOWN
  else sendReply("ERR,Unknown MONITOR command: " + cmd, serialNum);
}

// ########################################################## OVEN ##########################################################
void GammaParameters::handleOvenCommand(String cmd, int serialNum) {
  cmd.trim();
  cmd.toUpperCase();

  // GET COMMANDS
  if (cmd == "HTP?") sendReply(String(gpio[1]), serialNum);        // HEATER PUMP
  else if (cmd == "HT?") sendReply(String(gpio[0]), serialNum);    // HEATER
  else if (cmd == "FAN1?") sendReply(String(state_OVEN_FAN1), serialNum);
  else if (cmd == "FAN2?") sendReply(String(state_OVEN_FAN2), serialNum);
  else if (cmd == "FAN3?") sendReply(String(state_OVEN_FAN3), serialNum);
  else if (cmd == "FAN4?") sendReply(String(state_OVEN_FAN4), serialNum);
  else if (cmd == "TC1?") sendReply(String(TC[8]), serialNum);     // THERMOCOUPLE

  // SET COMMANDS (en retirant les 4 premiers caractères, ex. "HTP 1" → value = substring(4))
  else if (cmd.startsWith("HTP ")) gpio[1] = cmd.substring(4).toInt();
  else if (cmd.startsWith("HT ")) gpio[0] = cmd.substring(3).toInt();
  else if (cmd.startsWith("FAN1 ")) state_OVEN_FAN1 = cmd.substring(5).toInt();
  else if (cmd.startsWith("FAN2 ")) state_OVEN_FAN2 = cmd.substring(5).toInt();
  else if (cmd.startsWith("FAN3 ")) state_OVEN_FAN3 = cmd.substring(5).toInt();
  else if (cmd.startsWith("FAN4 ")) state_OVEN_FAN4 = cmd.substring(5).toInt();
  else if (cmd.startsWith("TC1 ")) TC[8] = cmd.substring(4).toFloat();

  // UNKNOWN
  else sendReply("ERR,Unknown OVEN command: " + cmd, serialNum);
}

// ###################################################### WATER COOLING #####################################################
void GammaParameters::handleWatercoolingCommand(String cmd, int serialNum) {
  cmd.trim();
  cmd.toUpperCase();

  // GET COMMANDS
  if (cmd == "TC1?") sendReply(String(TC[13]), serialNum);
  else if (cmd == "TC2?") sendReply(String(TC[14]), serialNum);
  else if (cmd == "PELT?") sendReply(String(DAC[2]), serialNum);
  else if (cmd == "FAN1?") sendReply(String(DAC[3]), serialNum);
  else if (cmd == "FAN2?") sendReply(String(DAC[3]), serialNum);

  // SET COMMANDS
  else if (cmd.startsWith("TC1 ")) TC[13] = cmd.substring(4).toFloat();
  else if (cmd.startsWith("TC2 ")) TC[14] = cmd.substring(4).toFloat();
  else if (cmd.startsWith("PELT ")) DAC[2] = cmd.substring(5).toInt();
  else if (cmd.startsWith("FAN1 ")) DAC[3] = cmd.substring(5).toInt();
  else if (cmd.startsWith("FAN2 ")) DAC[3] = cmd.substring(5).toInt();

  // UNKNOWN
  else sendReply("ERR,Unknown WTCOOL command: " + cmd, serialNum);
}

// ######################################################### MAGNET #########################################################
void GammaParameters::handleMagnetCommand(String cmd, int serialNum) {
  cmd.trim();
  cmd.toUpperCase();

  // GET COMMANDS
  if (cmd == "HT?") sendReply(String(gpio[8]), serialNum);
  else if (cmd == "TC1?") sendReply(String(TC[9]), serialNum);
  else if (cmd == "TC2?") sendReply(String(TC[10]), serialNum);
  else if (cmd == "TC3?") sendReply(String(TC[11]), serialNum);
  else if (cmd == "TC4?") sendReply(String(TC[12]), serialNum);

  // SET COMMANDS
  else if (cmd.startsWith("HT ")) gpio[8] = cmd.substring(3).toInt();
  else if (cmd.startsWith("TC1 ")) TC[9] = cmd.substring(4).toFloat();
  else if (cmd.startsWith("TC2 ")) TC[10] = cmd.substring(4).toFloat();
  else if (cmd.startsWith("TC3 ")) TC[11] = cmd.substring(4).toFloat();
  else if (cmd.startsWith("TC4 ")) TC[12] = cmd.substring(4).toFloat();

  // UNKNOWN
  else sendReply("ERR,Unknown MGNT command: " + cmd, serialNum);
}

// ########################################################## TTL ###########################################################
void GammaParameters::handleTTLCommand(String cmd, int serialNum) {
  int colon = cmd.indexOf(':');
  String type = colon != -1 ? cmd.substring(0, colon) : cmd;
  String sub = colon != -1 ? cmd.substring(colon + 1) : "";
  type.trim(); sub.trim(); type.toUpperCase(); sub.toUpperCase();

  // GET COMMANDS
  if (type == "OUT1?") sendReply(String(digitalRead(21)), serialNum);
  else if (type == "OUT2?") sendReply(String(digitalRead(14)), serialNum);
  else if (type == "IN1?")  sendReply(String(digitalRead(22)), serialNum);
  else if (type == "IN2?")  sendReply(String(digitalRead(30)), serialNum);
  else if ((type == "OUT1") && (sub == "DELAY?")) sendReply(String(TTL_OUT1_delay), serialNum);
  else if ((type == "OUT2") && (sub == "DELAY?")) sendReply(String(TTL_OUT2_delay), serialNum);
  else if ((type == "OUT1") && (sub == "ON?")) sendReply(String(TTL_OUT1_ON), serialNum);
  else if ((type == "OUT2") && (sub == "ON?")) sendReply(String(TTL_OUT2_ON), serialNum);
  else if ((type == "OUT1") && (sub == "OFF?")) sendReply(String(TTL_OUT1_OFF), serialNum);
  else if ((type == "OUT2") && (sub == "OFF?")) sendReply(String(TTL_OUT2_OFF), serialNum);
  else if ((type == "OUT1") && (sub == "NUM?")) sendReply(String(TTL_OUT1_num), serialNum);
  else if ((type == "OUT2") && (sub == "NUM?")) sendReply(String(TTL_OUT2_num), serialNum);
  else if ((type == "OUT1") && (sub == "CPULSE?")) sendReply(String(TTL_OUT1_continuous_pulse), serialNum);
  else if ((type == "OUT2") && (sub == "CPULSE?")) sendReply(String(TTL_OUT2_continuous_pulse), serialNum);
  else if ((type == "OUT1") && (sub == "CON?")) sendReply(String(TTL_OUT1_continuous_on), serialNum);
  else if ((type == "OUT2") && (sub == "CON?")) sendReply(String(TTL_OUT2_continuous_on), serialNum);
  else if ((type == "IN1") && (sub == "DELAY?")) sendReply(String(TTL_IN1_delay), serialNum);
  else if ((type == "IN2") && (sub == "DELAY?")) sendReply(String(TTL_IN2_delay), serialNum);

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
  else sendReply("ERR,Unknown TTL command: " + cmd, serialNum);
}

// ########################################################## SAFE ##########################################################
void GammaParameters::handleSafeCommand(String cmd, int serialNum) {
  cmd.trim();
  cmd.toUpperCase();

  // GET COMMANDS
  if (cmd == "LIGHT1?") sendReply(String(gpio[2]), serialNum);
  else if (cmd == "LIGHT2?") sendReply(String(gpio[3]), serialNum);
  else if (cmd == "INTLCK1?") sendReply(String(gpio[4]), serialNum);
  else if (cmd == "INTLCK2?") sendReply(String(gpio[5]), serialNum);
  else if (cmd == "INTLCK3?") sendReply(String(gpio[6]), serialNum);
  else if (cmd == "INTLCK4?") sendReply(String(gpio[7]), serialNum);

  // SET COMMANDS
  else if (cmd.startsWith("LIGHT1 ")) gpio[2] = cmd.substring(7).toInt();
  else if (cmd.startsWith("LIGHT2 ")) gpio[3] = cmd.substring(7).toInt();
  else if (cmd.startsWith("INTLCK1 ")) gpio[4] = cmd.substring(8).toInt();
  else if (cmd.startsWith("INTLCK2 ")) gpio[5] = cmd.substring(8).toInt();
  else if (cmd.startsWith("INTLCK3 ")) gpio[6] = cmd.substring(8).toInt();
  else if (cmd.startsWith("INTLCK4 ")) gpio[7] = cmd.substring(8).toInt();

  // UNKNOWN COMMAND
  else sendReply("ERR,Unknown SAFE command: " + cmd, serialNum);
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
