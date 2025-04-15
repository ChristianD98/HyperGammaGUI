using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace HyperGamma.Classes
{
    class Logger
    {
        private string filePath;
        private string separator;
        private Dictionary<string, List<double>> dataStorage;
        public string filename;

        public Logger()
        {
            string projectRoot = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName;
            string directory = Path.Combine(projectRoot, "Logs");
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            filename = $"log_{timestamp}.csv";
            filePath = Path.Combine(directory, filename);

            CultureInfo culture = CultureInfo.CurrentCulture;
            separator = (culture.TwoLetterISOLanguageName == "fr") ? ";" : ",";

            dataStorage = new Dictionary<string, List<double>>();
        }

        public void LogData(string dataType, double value)
        {
            if (!File.Exists(filePath))
            {
                WriteLineToFile("Timestamp", true); // Écrit l'en-tête avec BOM
            }

            if (!dataStorage.ContainsKey(dataType))
            {
                dataStorage[dataType] = new List<double>();

                // Ajouter la nouvelle colonne dans l'en-tête
                string[] lines = File.ReadAllLines(filePath);
                lines[0] += separator + dataType;
                WriteAllLinesToFile(lines); // Réécriture complète avec BOM
            }

            dataStorage[dataType].Add(value);
        }

        public void SaveToFile()
        {
            string timestamp = DateTime.Now.ToString("HH:mm:ss");
            string logEntry = timestamp;

            foreach (var key in dataStorage.Keys)
            {
                logEntry += separator + (dataStorage[key].Count > 0 ? dataStorage[key][0].ToString() : "");
                if (dataStorage[key].Count > 0)
                    dataStorage[key].RemoveAt(0);
            }

            WriteLineToFile(logEntry);
        }

        private void WriteLineToFile(string line, bool withBom = false)
        {
            var encoding = new UTF8Encoding(withBom);
            using (var stream = new FileStream(filePath, withBom ? FileMode.Create : FileMode.Append, FileAccess.Write))
            using (var writer = new StreamWriter(stream, encoding))
            {
                writer.WriteLine(line);
            }
        }

        private void WriteAllLinesToFile(string[] lines)
        {
            var encoding = new UTF8Encoding(true); // always with BOM
            using (var writer = new StreamWriter(filePath, false, encoding))
            {
                foreach (var line in lines)
                {
                    writer.WriteLine(line);
                }
            }
        }
    }
}
