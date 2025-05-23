using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;

namespace HyperGamma.Classes
{
    // Main class for managing Laser GPIB (General Purpose Interface Bus) communication
    // Enum to represent different communication statuses

    public partial class GammaSCPI
    {
        private SerialPort _serialPort;
        private System.Threading.Timer _commTimer;
        private string _portName;
        private int _baudRate;
        public bool Connected = false;


        string fullMessage =
                "LAS:FAN1?;" +
                "LAS:FAN2?;" +
                "LAS:PELT?;" +
                "LAS:TC1?;" +
                "MONITOR:TC1?;" +
                "MONITOR:TC2?;" +
                "MONITOR:TC3?;" +
                "MONITOR:TC4?;" +
                "MONITOR:TC5?;" +
                "MONITOR:TC6?;" +
                "MONITOR:TC7?;" +
                "MONITOR:TC8?;" +
                "OVEN:HTP?;" +
                "OVEN:HT?;" +
                "OVEN:FAN1?;" +
                "OVEN:FAN2?;" +
                "OVEN:FAN3?;" +
                "OVEN:FAN4?;" +
                "OVEN:TC1?;" +
                "WTCOOL:TC1?;" +
                "WTCOOL:TC2?;" +
                "WTCOOL:PELT?;" +
                "WTCOOL:FAN1?;" +
                "WTCOOL:FAN2?;" +
                "WTCOOL:WTP1?;" +
                "WTCOOL:WTP2?;" +
                "MGNT:HT?;" +
                "MGNT:TC1?;" +
                "MGNT:TC2?;" +
                "MGNT:TC3?;" +
                "MGNT:TC4?;" +
                "TTL:OUT1?;" +
                "TTL:OUT2?;" +
                "TTL:IN1?;" +
                "TTL:IN2?;" +
                "SAFE:LIGHT1?;" +
                "SAFE:LIGHT2?;" +
                "SAFE:INTLCK1?;" +
                "SAFE:INTLCK2?;" +
                "SAFE:INTLCK3?;" +
                "SAFE:INTLCK4?;";

        public Dictionary<string, float> data = new Dictionary<string, float>();
        private string _tempCommand = null;
        private const int ExpectedKeyCount = 41;


        public void Init(string portName, int baudRate = 115200)
        {
            _portName = portName;
            _baudRate = baudRate;
            TryOpenPort();
        }

        private void TryOpenPort()
        {
            try
            {
                // D'abord, on arrête proprement le timer
                StopTimer();

                // On recrée le port s’il existe déjà
                if (_serialPort != null)
                {
                    _serialPort.DataReceived -= null; // au cas où
                    _serialPort.Dispose();
                    _serialPort = null;
                }

                _serialPort = new SerialPort(_portName, _baudRate)
                {
                    NewLine = "\n",
                    ReadTimeout = 1000,
                    WriteTimeout = 1000
                };
                _serialPort.Open();
                //Connected = true;

                _commTimer = new System.Threading.Timer(commTimerFunc, null, 0, 100);
                Console.WriteLine("Port série ouvert.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur ouverture port : " + ex.Message);
            }
        }

        private void commTimerFunc(object state)
        {
            if (_serialPort == null || !_serialPort.IsOpen)
            {
                return;
            }
            try
            {
                string messageToSend = fullMessage;

                if (_tempCommand != null)
                {
                    messageToSend += _tempCommand;
                    _tempCommand = null;
                }

                SendCommand(messageToSend);
                string reply = ReadReply();

                if (string.IsNullOrWhiteSpace(reply))
                {
                    Console.WriteLine("Réponse vide.");
                    return;
                }

                string[] commands = fullMessage.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                string[] values = reply.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);

                if (commands.Length != values.Length)
                {
                    Console.WriteLine($"Erreur : {commands.Length} commandes mais {values.Length} réponses.");
                    Console.WriteLine($"Réponse brute : {reply}");
                    return;
                }

                for (int i = 0; i < commands.Length && i < values.Length; i++)
                {
                    string key = commands[i];
                    string valueString = values[i];

                    if (string.IsNullOrWhiteSpace(valueString))
                    {
                        Console.WriteLine($"Valeur vide pour {key}");
                        continue;
                    }

                    try
                    {
                        if (float.TryParse(valueString, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
                        {
                            if (data.ContainsKey(key))
                                data[key] = value;
                            else
                                data.Add(key, value);
                        }
                        else
                        {
                            Console.WriteLine($"Erreur de parsing pour {key} : {valueString}");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Exception pour {key} avec [{valueString}] : {ex.Message}");
                    }
                }
                if (!Connected && data.Count >= ExpectedKeyCount)
                {
                    Connected = true;
                    Console.WriteLine("GammaSCPI prêt : dictionnaire rempli.");
                }
            }
            catch (ObjectDisposedException)
            {
                Console.WriteLine("Timer déclenché alors que l'objet est déjà supprimé.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur dans commTimerFunc : " + ex.Message);
                Connected = false;
                Close();
            }
        }

        public void StopTimer()
        {
            try
            {
                _commTimer?.Change(Timeout.Infinite, Timeout.Infinite);
                _commTimer?.Dispose();
                _commTimer = null;
            }
            catch (ObjectDisposedException)
            {
                // Silencieusement ignorer
            }
        }

        public void Open()
        {
            if (!_serialPort.IsOpen)
            {
                _serialPort.Open();

            }
        }

        public void Close()
        {
            if (_serialPort.IsOpen)
            {
                _serialPort.Close();
                StopTimer();
                Connected = false;
            }
        }

        public void SendCommand(string command)
        {
            if (_serialPort != null && _serialPort.IsOpen)
            {
                try
                {
                    _serialPort.WriteLine(command);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Erreur SendCommand : " + ex.Message);
                    Connected = false;
                    Close();
                }
            }
        }

        // Sends a command to the unit and receives a response
        private string ReadReply()
        {
            try
            {
                if (_serialPort != null && _serialPort.IsOpen)
                    return _serialPort.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur ReadReply : " + ex.Message);
                Connected = false;
                Close();
            }
            return null;
        }

        public void AddCmd(string sCmd)
        {
            if (!string.IsNullOrWhiteSpace(sCmd))
            {
                if (!sCmd.EndsWith(";"))
                    sCmd += ";";

                _tempCommand = sCmd;
            }
        }
    }
}