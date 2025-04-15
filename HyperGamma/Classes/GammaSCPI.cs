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
        private System.Threading.Timer _reconnectTimer;
        private string _portName;
        private int _baudRate;
        public event Action<bool> ConnectionStatusChanged;
        private bool _isConnected = false;


        string fullMessage =
                "LAS:FAN1:GET?;" +
                "LAS:FAN2:GET?;" +
                "LAS:CURR:GET?;" +
                "LAS:PELT:GET?;" +
                "LAS:TC1:GET?;" +
                "LAS:STATE:GET?;" +
                "LAS:INTLCK:GET?;" +
                "MONITOR:TC1:GET?;" +
                "MONITOR:TC2:GET?;" +
                "MONITOR:TC3:GET?;" +
                "MONITOR:TC4:GET?;" +
                "MONITOR:TC5:GET?;" +
                "MONITOR:TC6:GET?;" +
                "MONITOR:TC7:GET?;" +
                "MONITOR:TC8:GET?;" +
                "OVEN:HTP:GET?;" +
                "OVEN:HT:GET?;" +
                "OVEN:FAN1:GET?;" +
                "OVEN:FAN2:GET?;" +
                "OVEN:FAN3:GET?;" +
                "OVEN:FAN4:GET?;" +
                "OVEN:TC1:GET?;" +
                "WTCOOL:TC1:GET?;" +
                "WTCOOL:TC2:GET?;" +
                "WTCOOL:PELT:GET?;" +
                "WTCOOL:FAN1:GET?;" +
                "WTCOOL:FAN2:GET?;" +
                "WTCOOL:WTP1:GET?;" +
                "WTCOOL:WTP2:GET?;" +
                "MGNT:HT:GET?;" +
                "MGNT:TC1:GET?;" +
                "MGNT:TC2:GET?;" +
                "MGNT:TC3:GET?;" +
                "MGNT:TC4:GET?;" +
                "TTL:OUT1:GET?;" +
                "TTL:OUT2:GET?;" +
                "TTL:IN1:GET?;" +
                "TTL:IN2:GET?;" +
                "SAFE:LIGHT1:GET?;" +
                "SAFE:LIGHT2:GET?;" +
                "SAFE:INTLCK1:GET?;" +
                "SAFE:INTLCK2:GET?;" +
                "SAFE:INTLCK3:GET?;" +
                "SAFE:INTLCK4:GET?;";

        public Dictionary<string, double> data = new Dictionary<string, double>();
        private string _tempCommand = null;
        private string messageToSend;


        public bool Init(string portName, int baudRate = 115200)
        {
            _portName = portName;
            _baudRate = baudRate;
            return TryOpenPort();
        }

        private bool TryOpenPort()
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
                UpdateConnectionStatus(true);

                _commTimer = new System.Threading.Timer(commTimerFunc, null, 0, 100);
                Console.WriteLine("Port série ouvert.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur ouverture port : " + ex.Message);
                StartReconnectLoop();
                return false;
            }
        }

        private void StartReconnectLoop()
        {
            UpdateConnectionStatus(false);
            StopTimer();

            _reconnectTimer = new System.Threading.Timer(_ =>
            {
                Console.WriteLine("Tentative de reconnexion...");
                if (TryOpenPort())
                {
                    _reconnectTimer?.Change(Timeout.Infinite, Timeout.Infinite); // Stop reconnexion
                    _reconnectTimer?.Dispose();
                    _reconnectTimer = null;
                }
            }, null, 2000, 2000); // Toutes les 2 secondes
        }

        private void commTimerFunc(object state)
        {
            if (_serialPort == null || !_serialPort.IsOpen)
            {
                StartReconnectLoop();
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
                        if (double.TryParse(valueString, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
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
            }
            catch (ObjectDisposedException)
            {
                Console.WriteLine("Timer déclenché alors que l'objet est déjà supprimé.");
                StartReconnectLoop();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur dans commTimerFunc : " + ex.Message);
                UpdateConnectionStatus(false);
                StartReconnectLoop();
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
        private void UpdateConnectionStatus(bool newStatus)
        {
            if (_isConnected != newStatus)
            {
                _isConnected = newStatus;
                ConnectionStatusChanged?.Invoke(_isConnected);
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
                    UpdateConnectionStatus(false);
                    StartReconnectLoop();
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
                UpdateConnectionStatus(false);
                StartReconnectLoop();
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