using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HyperGamma.Classes
{
    class Logger
    {
        private string filePath;
        private string separator;
        private Dictionary<string, List<double>> dataStorage;

        public Logger(string filename = "log.csv")
        {
            string directory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            filePath = Path.Combine(directory, $"log_{timestamp}.csv");

            CultureInfo culture = CultureInfo.CurrentCulture;
            separator = (culture.TwoLetterISOLanguageName == "fr") ? ";" : ",";

            dataStorage = new Dictionary<string, List<double>>();
        }

        public void LogData(string dataType, double value)
        {
            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, "Timestamp"); // On démarre avec juste la colonne "Timestamp"
            }
            if (!dataStorage.ContainsKey(dataType))
            {
                dataStorage[dataType] = new List<double>();

                // Ajouter la nouvelle colonne dans le fichier si elle n'existe pas
                string[] lines = File.ReadAllLines(filePath);
                lines[0] += separator + dataType;

                File.WriteAllText(filePath, string.Join("\n", lines));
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
                dataStorage[key].RemoveAt(0); // On enlève la valeur enregistrée
            }

            File.AppendAllText(filePath, "\n" + logEntry);
        }
    }

}
