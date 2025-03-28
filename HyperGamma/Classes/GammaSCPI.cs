using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace HyperGamma.Classes
{
    // Main class for managing Laser GPIB (General Purpose Interface Bus) communication
    // Enum to represent different communication statuses
  
    public partial class GammaSCPI
    {
        private SerialPort _serialPort;

        public bool Init(string portName, int baudRate = 9600)
        {
            _serialPort = new SerialPort(portName, baudRate);
            _serialPort.NewLine = "\n";
            _serialPort.ReadTimeout = 1000;
            _serialPort.WriteTimeout = 1000;
            return true;
        }

        public void Open()
        {
            if (!_serialPort.IsOpen)
            {
                _serialPort.Open();
                Console.WriteLine("Serial port opened.");
            }
        }

        public void Close()
        {
            if (_serialPort.IsOpen)
            {
                _serialPort.Close();
                Console.WriteLine("Serial port closed.");
            }
        }

        public void SendCommand(string command)
        {
            Console.WriteLine($">> {command}");
            _serialPort.WriteLine(command);
        }

        // Sends a command to the unit and receives a response
        private void SendToUnit(string sCmd)
        {
           
        }

        private string ReadUnit()
        {
            return "hello";
        }

        // Closes down the communication and stops the I/O thread
        public void Closedown()
        {
           
        }
        
    }
}