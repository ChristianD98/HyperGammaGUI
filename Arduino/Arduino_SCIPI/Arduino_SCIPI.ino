String input;
String state_LAS_FAN1 = "0";
String state_LAS_FAN2 = "0";
String state_LAS_CURR = "0";
String state_LAS_PELT = "0";
String state_LAS_TC1 = "0";
String state_LAS_STATE = "0";
String state_LAS_INTLCK = "0";
String state_MONITOR_TC1 = "0";
String state_MONITOR_TC2 = "0";
String state_MONITOR_TC3 = "0";
String state_MONITOR_TC4 = "0";
String state_MONITOR_TC5 = "0";
String state_MONITOR_TC6 = "0";
String state_MONITOR_TC7 = "0";
String state_MONITOR_TC8 = "0";
String state_OVEN_HTP = "0";
String state_OVEN_HT = "0";
String state_OVEN_FAN1 = "0";
String state_OVEN_FAN2 = "0";
String state_OVEN_FAN3 = "0";
String state_OVEN_FAN4 = "0";
String state_OVEN_TC1 = "0";
String state_WTCOOL_TC1 = "0";
String state_WTCOOL_TC2 = "0";
String state_WTCOOL_PELT = "0";
String state_WTCOOL_FAN1 = "0";
String state_WTCOOL_FAN2 = "0";
String state_WTCOOL_WTP1 = "0";
String state_WTCOOL_WTP2 = "0";
String state_MGNT_HT = "0";
String state_MGNT_TC1 = "0";
String state_MGNT_TC2 = "0";
String state_MGNT_TC3 = "0";
String state_MGNT_TC4 = "0";
String state_TTL_OUT1 = "0";
String state_TTL_OUT2 = "0";
String state_TTL_IN1 = "0";
String state_TTL_IN2 = "0";
String state_SAFE_LIGHT1 = "0";
String state_SAFE_LIGHT2 = "0";
String state_SAFE_INTLCK1 = "0";
String state_SAFE_INTLCK2 = "0";
String state_SAFE_INTLCK3 = "0";
String state_SAFE_INTLCK4 = "0";

void setup() {
  Serial.begin(115200);
  Serial1.begin(115200);
}

void loop() {
  static String buffer = "";

  // Lecture du port Serial (PC)
  while (Serial.available()) {
    char c = Serial.read();
    if (c == '\n') {
      buffer.trim();
      buffer.toUpperCase();
      splitAndExecuteCommands(buffer, 0);  // 0 = Serial
      buffer = "";
    } else {
      buffer += c;
    }
  }

  if (Serial1.available()) {
    input = Serial1.readStringUntil('\n');
    input.trim(); input.toUpperCase();
    splitAndExecuteCommands(input, 1);  // 1 = Serial1
    //Serial.println(input);
  }
}

void splitAndExecuteCommands(String fullCommand, int serialNum) {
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

void sendReply(String msg, int serialNum) {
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

void handleSCPICommand(String command, int serialNum) {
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
void handleLaserCommand(String cmd, int serialNum) {
  int colon = cmd.indexOf(':');
  String type = colon != -1 ? cmd.substring(0, colon) : cmd;
  String sub = colon != -1 ? cmd.substring(colon + 1) : "";
  type.trim(); sub.trim(); type.toUpperCase(); sub.toUpperCase();

  // GET COMMAND
  if (type == "FAN1" && sub == "GET?") sendReply(state_LAS_FAN1, serialNum);          // FAN 1
  else if (type == "FAN2" && sub == "GET?") sendReply(state_LAS_FAN2, serialNum);     // FAN 2
  else if (type == "CURR" && sub == "GET?") sendReply(state_LAS_CURR, serialNum);     // CURRENT
  else if (type == "PELT" && sub == "GET?") sendReply(state_LAS_PELT, serialNum);     // PELTIER
  else if (type == "TC1" && sub == "GET?") sendReply(state_LAS_TC1, serialNum);      // THERMOCOUPLE 1
  else if (type == "STATE" && sub == "GET?") sendReply(state_LAS_STATE, serialNum);   // STATE
  else if (type == "INTLCK" && sub == "GET?") sendReply(state_LAS_INTLCK, serialNum); // INTERLOCK

  // SET COMMAND
  else if (type == "FAN1" && sub.startsWith("SET ")) state_LAS_FAN1 = sub.substring(4);     // FAN 1
  else if (type == "FAN2" && sub.startsWith("SET ")) state_LAS_FAN2 = sub.substring(4);     // FAN 2
  else if (type == "CURR" && sub.startsWith("SET ")) state_LAS_CURR = sub.substring(4);     // CURRENT
  else if (type == "PELT" && sub.startsWith("SET ")) state_LAS_PELT = sub.substring(4);     // PELTIER
  else if (type == "STATE" && sub.startsWith("SET ")) state_LAS_STATE = sub.substring(4);   // STATE
  else if (type == "INTLCK" && sub.startsWith("SET ")) state_LAS_INTLCK = sub.substring(4); // INTERLOCK

  // UNKNOWN COMMAND
  else sendReply("ERR,Unknown LAS command: " + type, serialNum);
}

// ######################################################## MONITOR #########################################################
void handleMonitoringCommand(String cmd, int serialNum) {
  int colon = cmd.indexOf(':');
  String type = colon != -1 ? cmd.substring(0, colon) : cmd;
  String sub = colon != -1 ? cmd.substring(colon + 1) : "";
  sub.trim(); type.trim(); sub.toUpperCase(); type.toUpperCase();

  // GET COMMAND
  if (type == "TC1" && sub == "GET?") sendReply(state_MONITOR_TC1, serialNum);       // THERMOCOUPLE 1
  else if (type == "TC2" && sub == "GET?") sendReply(state_MONITOR_TC2, serialNum);  // THERMOCOUPLE 2
  else if (type == "TC3" && sub == "GET?") sendReply(state_MONITOR_TC3, serialNum);  // THERMOCOUPLE 3
  else if (type == "TC4" && sub == "GET?") sendReply(state_MONITOR_TC4, serialNum);  // THERMOCOUPLE 4
  else if (type == "TC5" && sub == "GET?") sendReply(state_MONITOR_TC5, serialNum);  // THERMOCOUPLE 5
  else if (type == "TC6" && sub == "GET?") sendReply(state_MONITOR_TC6, serialNum);  // THERMOCOUPLE 6
  else if (type == "TC7" && sub == "GET?") sendReply(state_MONITOR_TC7, serialNum);  // THERMOCOUPLE 7
  else if (type == "TC8" && sub == "GET?") sendReply(state_MONITOR_TC8, serialNum);  // THERMOCOUPLE 8
  
  // UNKNOWN COMMAND
  else sendReply("ERR,Unknown MONITOR command: " + type, serialNum);
}

// ########################################################## OVEN ##########################################################
void handleOvenCommand(String cmd, int serialNum){
  int colon = cmd.indexOf(':');
  String type = colon != -1 ? cmd.substring(0, colon) : cmd;
  String sub = colon != -1 ? cmd.substring(colon + 1) : "";
  type.trim(); sub.trim(); type.toUpperCase(); sub.toUpperCase();

  // GET COMMAND
  if (type == "HTP" && sub == "GET?") sendReply(state_OVEN_HTP, serialNum);       // HEATER PUMP
  else if (type == "HT" && sub == "GET?") sendReply(state_OVEN_HT, serialNum);    // HEATER
  else if (type == "FAN1" && sub == "GET?")sendReply(state_OVEN_FAN1, serialNum); // FAN 1
  else if (type == "FAN2" && sub == "GET?")sendReply(state_OVEN_FAN2, serialNum); // FAN 2
  else if (type == "FAN3" && sub == "GET?")sendReply(state_OVEN_FAN3, serialNum); // FAN 3
  else if (type == "FAN4" && sub == "GET?")sendReply(state_OVEN_FAN4, serialNum); // FAN 4
  else if (type == "TC1" && sub == "GET?") sendReply(state_OVEN_TC1, serialNum); // THERMOCOUPLE 1

  // SET COMMAND
  else if (type == "HTP" && sub.startsWith("SET ")) state_OVEN_HTP = sub.substring(4);    // HEATER PUMP
  else if (type == "HT" && sub.startsWith("SET ")) state_OVEN_HT = sub.substring(4);      // HEATER PUMP
  else if (type == "FAN1" && sub.startsWith("SET ")) state_OVEN_FAN1 = sub.substring(4);  // FAN 1
  else if (type == "FAN2" && sub.startsWith("SET ")) state_OVEN_FAN2 = sub.substring(4);  // FAN 2
  else if (type == "FAN3" && sub.startsWith("SET ")) state_OVEN_FAN3 = sub.substring(4);  // FAN 3
  else if (type == "FAN4" && sub.startsWith("SET ")) state_OVEN_FAN4 = sub.substring(4);  // FAN 4
  else if (type == "TC1" && sub.startsWith("SET ")) state_OVEN_TC1 = sub.substring(4);    // FAN 4
 
  // UNKNOWN COMMAND
  else sendReply("ERR,Unknown OVEN command: " + type, serialNum);
}

// ###################################################### WATER COOLING #####################################################
void handleWatercoolingCommand(String cmd, int serialNum) {
  int colon = cmd.indexOf(':');
  String type = colon != -1 ? cmd.substring(0, colon) : cmd;
  String sub = colon != -1 ? cmd.substring(colon + 1) : "";
  type.trim(); sub.trim(); type.toUpperCase(); sub.toUpperCase();

  // GET COMMAND
  if (type == "TC1" && sub == "GET?") sendReply(state_WTCOOL_TC1, serialNum);         // THERMOCOUPLE 1
  else if (type == "TC2" && sub == "GET?") sendReply(state_WTCOOL_TC2, serialNum);    // THERMOCOUPLE 2
  else if (type == "PELT" && sub == "GET?")sendReply(state_WTCOOL_PELT, serialNum);   // PELTIER
  else if (type == "FAN1" && sub == "GET?")sendReply(state_WTCOOL_FAN1, serialNum);   // FAN 1
  else if (type == "FAN2" && sub == "GET?")sendReply(state_WTCOOL_FAN2, serialNum);   // FAN 2
  else if (type == "WTP1" && sub == "GET?")sendReply(state_WTCOOL_WTP1, serialNum);   // WATER PUMP 1
  else if (type == "WTP2" && sub == "GET?") sendReply(state_WTCOOL_WTP2, serialNum); // WATER PUMP 2

  // SET COMMAND
  else if (type == "TC1" && sub.startsWith("SET ")) state_WTCOOL_TC1 = sub.substring(4);    // THERMOCOUPLE 1
  else if (type == "TC2" && sub.startsWith("SET ")) state_WTCOOL_TC2 = sub.substring(4);    // THERMOCOUPLE 2
  else if (type == "PELT" && sub.startsWith("SET ")) state_WTCOOL_PELT = sub.substring(4);  // PELTIER
  else if (type == "FAN1" && sub.startsWith("SET ")) state_WTCOOL_FAN1 = sub.substring(4);  // FAN 1
  else if (type == "FAN2" && sub.startsWith("SET ")) state_WTCOOL_FAN2 = sub.substring(4);  // FAN 2
  else if (type == "WTP1" && sub.startsWith("SET ")) state_WTCOOL_WTP1 = sub.substring(4);  // WATER PUMP 1
  else if (type == "WTP2" && sub.startsWith("SET ")) state_WTCOOL_WTP2 = sub.substring(4);  // WATER PUMP 2

  // UNKNOWN COMMAND
  else sendReply("ERR,Unknown WTCOOL command: " + type, serialNum);
}

// ######################################################### MAGNET #########################################################
void handleMagnetCommand(String cmd, int serialNum) {
  int colon = cmd.indexOf(':');
  String type = colon != -1 ? cmd.substring(0, colon) : cmd;
  String sub = colon != -1 ? cmd.substring(colon + 1) : "";
  type.trim(); sub.trim(); type.toUpperCase(); sub.toUpperCase();

  // GET COMMAND
  if (type == "HT" && sub == "GET?") sendReply(state_MGNT_HT, serialNum);         // HEATER 1
  else if (type == "TC1" && sub == "GET?") sendReply(state_MGNT_TC1, serialNum);  // THERMOCOUPLE 1
  else if (type == "TC2" && sub == "GET?") sendReply(state_MGNT_TC2, serialNum);   // THERMOCOUPLE 2
  else if (type == "TC3" && sub == "GET?") sendReply(state_MGNT_TC3, serialNum);   // THERMOCOUPLE 3
  else if (type == "TC4" && sub == "GET?") sendReply(state_MGNT_TC4, serialNum);   // THERMOCOUPLE 4

  // SET COMMAND
  else if (type == "HT" && sub.startsWith("SET ")) state_MGNT_HT = sub.substring(4);    // THERMOCOUPLE 1
  else if (type == "TC1" && sub.startsWith("SET ")) state_MGNT_TC1 = sub.substring(4);  // THERMOCOUPLE 2
  else if (type == "TC2" && sub.startsWith("SET ")) state_MGNT_TC2 = sub.substring(4);  // PELTIER
  else if (type == "TC3" && sub.startsWith("SET ")) state_MGNT_TC3 = sub.substring(4);  // FAN 1
  else if (type == "TC4" && sub.startsWith("SET ")) state_MGNT_TC4 = sub.substring(4);  // FAN 2

  // UNKNOWN COMMAND
  else sendReply("ERR,Unknown MGNT command: " + type, serialNum);
}

// ########################################################## TTL ###########################################################
void handleTTLCommand(String cmd, int serialNum) {
  int colon = cmd.indexOf(':');
  String type = colon != -1 ? cmd.substring(0, colon) : cmd;
  String sub = colon != -1 ? cmd.substring(colon + 1) : "";
  type.trim(); sub.trim(); type.toUpperCase(); sub.toUpperCase();

  // GET COMMAND
  if (type == "OUT1" && sub == "GET?") sendReply(state_TTL_OUT1, serialNum);      // TTL OUT 1
  else if (type == "OUT2" && sub == "GET?") sendReply(state_TTL_OUT2, serialNum); // TTL OUT 2
  else if (type == "IN1" && sub == "GET?")sendReply(state_TTL_IN1, serialNum);    // TTL IN 1
  else if (type == "IN2" && sub == "GET?")sendReply(state_TTL_IN2, serialNum);    // TTL IN 2

  // SET COMMAND
  else if (type == "OUT1" && sub.startsWith("SET ")) state_TTL_OUT1 = sub.substring(4); // TTL OUT 1
  else if (type == "OUT2" && sub.startsWith("SET ")) state_TTL_OUT2 = sub.substring(4); // TTL OUT 2
  else if (type == "IN1" && sub.startsWith("SET ")) state_TTL_IN1 = sub.substring(4);   // TTL IN 1
  else if (type == "IN2" && sub.startsWith("SET ")) state_TTL_IN2 = sub.substring(4);   // TTL IN 2

  // UNKNOWN COMMAND
  else sendReply("ERR,Unknown TTL command: " + type + " " + sub, serialNum);
}

// ########################################################## SAFE ##########################################################
void handleSafeCommand(String cmd, int serialNum) {
  int colon = cmd.indexOf(':');
  String type = colon != -1 ? cmd.substring(0, colon) : cmd;
  String sub = colon != -1 ? cmd.substring(colon + 1) : "";
  type.trim(); sub.trim(); type.toUpperCase(); sub.toUpperCase();

  // GET COMMAND
  if (type == "LIGHT1" && sub == "GET?") sendReply(state_SAFE_LIGHT1, serialNum);       // LIGHT 1
  else if (type == "LIGHT2" && sub == "GET?") sendReply(state_SAFE_LIGHT2, serialNum);  // LIGHT 2
  else if (type == "INTLCK1" && sub == "GET?")sendReply(state_SAFE_INTLCK1, serialNum); // INTERLOCK 1
  else if (type == "INTLCK2" && sub == "GET?")sendReply(state_SAFE_INTLCK2, serialNum); // INTERLOCK 2
  else if (type == "INTLCK3" && sub == "GET?")sendReply(state_SAFE_INTLCK3, serialNum); // INTERLOCK 3
  else if (type == "INTLCK4" && sub == "GET?")sendReply(state_SAFE_INTLCK4, serialNum); // INTERLOCK 4

  // SET COMMAND
  else if (type == "LIGHT1" && sub.startsWith("SET ")) state_SAFE_LIGHT1 = sub.substring(4);    // TTL OUT 1
  else if (type == "LIGHT2" && sub.startsWith("SET ")) state_SAFE_LIGHT2 = sub.substring(4);    // TTL OUT 2
  else if (type == "INTLCK1" && sub.startsWith("SET ")) state_SAFE_INTLCK1 = sub.substring(4);  // TTL IN 1
  else if (type == "INTLCK2" && sub.startsWith("SET ")) state_SAFE_INTLCK2 = sub.substring(4);  // TTL IN 2
  else if (type == "INTLCK3" && sub.startsWith("SET ")) state_SAFE_INTLCK3 = sub.substring(4);  // TTL IN 1
  else if (type == "INTLCK4" && sub.startsWith("SET ")) state_SAFE_INTLCK4 = sub.substring(4);  // TTL IN 2

  // UNKNOWN COMMAND
  else sendReply("ERR,Unknown SAFE command: " + type + " " + sub, serialNum);
}