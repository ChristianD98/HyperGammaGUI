using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.Win32;


namespace HyperGamma
{
    public partial class CalibrationWindow : Window
    {
        private List<uint> selectedChannels;
        private Dictionary<Tuple<uint, string>, TextBox> calibrationInputs = new Dictionary<Tuple<uint, string>, TextBox>();
        public Dictionary<uint, (double a, double b, double c)> CalibrationResults { get; private set; } = new Dictionary<uint, (double, double, double)>();


        public CalibrationWindow(List<uint> selectedChannels)
        {
            InitializeComponent();
            this.selectedChannels = selectedChannels;


            BuildCalibrationGrid();
        }
        private void BuildCalibrationGrid()
        {
            CalibrationGrid.Children.Clear();
            CalibrationGrid.RowDefinitions.Clear();
            CalibrationGrid.ColumnDefinitions.Clear();

            // Colonnes : CH, a, b, c
            CalibrationGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(80) }); // CH label
            CalibrationGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) }); // a
            CalibrationGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) }); // b
            CalibrationGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) }); // c


            // Ligne d'entête
            CalibrationGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // En-tête
            AddHeader("CH", 0, 0);
            AddHeader("a", 0, 1);
            AddHeader("b", 0, 2);
            AddHeader("c", 0, 3);

            int row = 1;
            foreach (uint channel in selectedChannels)
            {
                CalibrationGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

                AddLabel($"CH{channel}", row, 0);

                foreach (string coef in new[] { "a", "b", "c" })
                {
                    TextBox tb = new TextBox
                    {
                        Width = 80,
                        Margin = new Thickness(2),
                        Text = "0.0"
                    };

                    CalibrationGrid.Children.Add(tb);
                    Grid.SetRow(tb, row);

                    int column = coef == "a" ? 1 : coef == "b" ? 2 : 3;
                    Grid.SetColumn(tb, column);

                    calibrationInputs[Tuple.Create(channel, coef)] = tb;
                }
                row++;
            }
        }
        private void AddHeader(string text, int row, int col)
        {
            TextBlock header = new TextBlock
            {
                Text = text,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(4),
                Foreground = SystemColors.ControlLightBrush
            };
            CalibrationGrid.Children.Add(header);
            Grid.SetRow(header, row);
            Grid.SetColumn(header, col);
        }

        private void AddLabel(string text, int row, int col)
        {
            TextBlock label = new TextBlock
            {
                Text = text,
                Margin = new Thickness(4),
                Foreground = SystemColors.ControlLightBrush
            };
            CalibrationGrid.Children.Add(label);
            Grid.SetRow(label, row);
            Grid.SetColumn(label, col);
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Génère les lignes CSV
                var csvLines = new List<string>
                {
                    "CH,a,b,c" // en-tête
                };

                foreach (uint channel in selectedChannels)
                {
                    string a = calibrationInputs[Tuple.Create(channel, "a")].Text;
                    string b = calibrationInputs[Tuple.Create(channel, "b")].Text;
                    string c = calibrationInputs[Tuple.Create(channel, "c")].Text;

                    string line = $"CH{channel},{a},{b},{c}";
                    csvLines.Add(line);
                }

                // Dossier Calibration
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string projectRoot = System.IO.Path.GetFullPath(System.IO.Path.Combine(baseDir, @"..\.."));
                string calibrationDir = System.IO.Path.Combine(projectRoot, "Calibration");
                System.IO.Directory.CreateDirectory(calibrationDir);

                // Nom par défaut
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
                string defaultFileName = $"Calibration_{timestamp}.csv";

                // Ouvre une boîte de sauvegarde
                SaveFileDialog saveDialog = new SaveFileDialog
                {
                    InitialDirectory = calibrationDir,
                    FileName = defaultFileName,
                    Filter = "CSV files (*.csv)|*.csv",
                    Title = "Save calibration file"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    System.IO.File.WriteAllLines(saveDialog.FileName, csvLines);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving calibration: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            /*
            try
            {
                // Génère les lignes CSV
                var csvLines = new List<string>
                {
                    "CH,a,b,c" // en-tête
                };

                foreach (uint channel in selectedChannels)
                {
                    string a = calibrationInputs[Tuple.Create(channel, "a")].Text;
                    string b = calibrationInputs[Tuple.Create(channel, "b")].Text;
                    string c = calibrationInputs[Tuple.Create(channel, "c")].Text;

                    string line = $"CH{channel},{a},{b},{c}";
                    csvLines.Add(line);
                }

                // Dossier Calibration
                string runFolder = mainWindow.dataLogger.runDirectory;
                string calibrationDir = System.IO.Path.Combine(runFolder, "calibration");
                System.IO.Directory.CreateDirectory(calibrationDir);

                // Nom du fichier CSV basé sur le nom du run
                string runName = System.IO.Path.GetFileName(runFolder);
                string filePath = System.IO.Path.Combine(calibrationDir, $"{runName}.csv");

                // Écriture directe du fichier
                System.IO.File.WriteAllLines(filePath, csvLines);

                MessageBox.Show($"Calibration file saved to:\n{filePath}", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving calibration: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
             */
        }

        private void ImportButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string projectRoot = System.IO.Path.GetFullPath(System.IO.Path.Combine(baseDir, @"..\.."));
                string calibrationDir = System.IO.Path.Combine(projectRoot, "Calibration");

                OpenFileDialog openFileDialog = new OpenFileDialog
                {
                    InitialDirectory = calibrationDir,
                    Filter = "CSV files (*.csv)|*.csv",
                    Title = "Import calibration file"
                };

                if (openFileDialog.ShowDialog() == true)
                {
                    string[] lines = System.IO.File.ReadAllLines(openFileDialog.FileName);
                    int updatedCount = 0;

                    for (int i = 1; i < lines.Length; i++) // Skip header
                    {
                        string line = lines[i];
                        var parts = line.Split(',');

                        if (parts.Length != 4)
                        {
                            MessageBox.Show($"Invalid format on line {i + 1}. Expected 4 values (CH,a,b,c).", "Import Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        string channelStr = parts[0].Replace("CH", "");
                        if (!uint.TryParse(channelStr, out uint channel))
                        {
                            MessageBox.Show($"Invalid channel ID on line {i + 1}: '{parts[0]}'", "Import Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        if (!selectedChannels.Contains(channel))
                        {
                            // Ignore silently — you could also log skipped channels if desired
                            continue;
                        }

                        // Remplir les TextBox correspondantes
                        calibrationInputs[Tuple.Create(channel, "a")].Text = parts[1];
                        calibrationInputs[Tuple.Create(channel, "b")].Text = parts[2];
                        calibrationInputs[Tuple.Create(channel, "c")].Text = parts[3];

                        updatedCount++;
                    }

                    if (updatedCount == 0)
                    {
                        MessageBox.Show("No matching channels found in the calibration file.", "Import", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                    else
                    {
                        MessageBox.Show($"Calibration imported for {updatedCount} channel(s).", "Import Successful", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error importing calibration: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void ApplyButton_Click(object sender, RoutedEventArgs e)
        {
            var result = new Dictionary<uint, (double a, double b, double c)>();

            foreach (var channel in selectedChannels)
            {
                try
                {
                    string aText = calibrationInputs[Tuple.Create(channel, "a")].Text;
                    string bText = calibrationInputs[Tuple.Create(channel, "b")].Text;
                    string cText = calibrationInputs[Tuple.Create(channel, "c")].Text;

                    if (double.TryParse(aText, out double a) &&
                        double.TryParse(bText, out double b) &&
                        double.TryParse(cText, out double c))
                    {
                        result[channel] = (a, b, c);
                    }
                    else
                    {
                        MessageBox.Show($"Invalid input for CH{channel}. Please ensure a, b, and c are numbers.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }
                catch
                {
                    MessageBox.Show($"Error reading values for CH{channel}.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }

            CalibrationResults = result;
            this.DialogResult = true;
            this.Close();
        }

    }
}