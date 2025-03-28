using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using LiveCharts;
using LiveCharts.Wpf;
using LiveCharts.Wpf.Charts.Base;
using HyperGamma.Classes;
using System.Windows.Threading;
using LiveCharts.Defaults;
using System.Windows.Media.Media3D;
using Tinkerforge;
using System.Diagnostics;

namespace HyperGamma
{
    public partial class MainWindow : Window
    {
        private ThermalCameraManager cameraManager;
        private WriteableBitmap thermalBitmap;
        private bool measurement = false;
        private bool isFanOn = false;
        private bool isLaserOn = false;
        private bool isHeatOn = false;
        private bool isWaterPumpOn = false;
        private double SafetyLimit = 30.0;
        private Border RestrictedZone;
        private Thumb safetyLimitMarker;

        private DispatcherTimer timer;
        private DispatcherTimer SCIPItimer;
        private int elapsedSeconds = 0;
        private int measurementTimer = 0;

        private GammaSCPI gammaCOMMS;
        private bool communicationState;

        private Logger dataLogger;

        Color defaultBlue = (Color)ColorConverter.ConvertFromString("#4FC3FF"); // RGB : (79, 195, 255)
        Color defaultGreen = (Color)ColorConverter.ConvertFromString("#00E396"); // RGB : (0, 227, 150)
        Color defaultYellow = (Color)ColorConverter.ConvertFromString("#FEB019"); // RGB : (254, 176, 25)
        Color defaultRed = (Color)ColorConverter.ConvertFromString("#FF4560"); // RGB : (255, 69, 96)
        Color defaultPurple = (Color)ColorConverter.ConvertFromString("#775DD0"); // RGB : (119, 93, 208)
        Color defaultOrange = (Color)ColorConverter.ConvertFromString("#FF7630"); // RGB : (255, 118, 48)
        Color defaultPink = (Color)ColorConverter.ConvertFromString("#FF66C3"); // RGB : (255, 102, 195)

        public MainWindow()
        {
            InitializeComponent();

            // Communication Initialization
            gammaCOMMS = new GammaSCPI();
            communicationState = gammaCOMMS.Init("COM6",9600);

            try
            {
                gammaCOMMS.Open();
                Console.WriteLine("Press Enter to stop...");
                Console.ReadLine(); // Keep app running
            }
            finally
            {
                gammaCOMMS.Close();
            }

            // Thermic Camera Initialization
            cameraManager = new ThermalCameraManager();
            cameraManager.ImageUpdated += UpdateThermalImage;
            cameraManager.Connect();
            

            // Timer Initialization
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += GraphAcquisition;
            timer.Start();

            // Timer Initialization
            SCIPItimer = new DispatcherTimer();
            SCIPItimer.Interval = TimeSpan.FromSeconds(1);
            SCIPItimer.Tick += GraphAcquisition;
            SCIPItimer.Start();


            UpdateSafetyLimitMarker();

            


            // Lier les données au graphique
            ConfigureGraph(LaserGraph, "Current (A)");
            LaserGraph.AxisX.Add(CreateTimeAxis());
            LaserGraph.Series = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Current",
                    Values = new ChartValues<ObservablePoint> { },
                    Stroke = new SolidColorBrush(defaultYellow),
                    Fill = new SolidColorBrush(Color.FromArgb(20, 254, 176, 25)),
                    ScalesYAt = 0,
                    PointGeometry = null,
                },
                new LineSeries
                {
                    Title = "Command",
                    Values = new ChartValues<ObservablePoint>(),
                    Stroke = new SolidColorBrush(defaultYellow),
                    StrokeDashArray = new DoubleCollection { 5, 2 }, // Pointillé
                    Fill = Brushes.Transparent,
                    ScalesYAt = 0,
                    PointGeometry = null,
                    LineSmoothness = 0,
                },
                new LineSeries
                {
                    Title = "Power",
                    Values = new ChartValues<ObservablePoint> { },
                    Stroke = new SolidColorBrush(defaultGreen),
                    Fill = new SolidColorBrush(Color.FromArgb(20, 0, 227, 150)),
                    ScalesYAt = 1,
                    PointGeometry = null,
                },
            };
            if (LaserGraph.AxisY.Count > 0)
            {
                LaserGraph.AxisY[0].MinValue = 0;
                LaserGraph.AxisY[0].MaxValue = 40;
            }
            LaserGraph.AxisY.Add(new Axis
            {
                Title = "\nPower (W)",
                FontSize = 14,
                MinValue = 0,
                MaxValue = 200,
                FontFamily = new FontFamily("Segoe UI"),
                Foreground = Brushes.White,
                LabelFormatter = value => value.ToString(),
                Position = AxisPosition.RightTop,
                Separator = new LiveCharts.Wpf.Separator { StrokeThickness = 0 }
            });

            ConfigureGraph(TemperatureGraph, "Temperature (°C)");
            TemperatureGraph.AxisX.Add(CreateTimeAxis(true, true));

            // Onglet monitoring

            ConfigureGraph(TC1Graph, "TC1"); // TC1
            TC1Graph.AxisX.Add(CreateTimeAxis());
            ConfigureGraph(TC2Graph, "TC2"); // TC2
            TC2Graph.AxisX.Add(CreateTimeAxis());
            ConfigureGraph(TC3Graph, "TC3"); // TC3
            TC3Graph.AxisX.Add(CreateTimeAxis());
            ConfigureGraph(TC4Graph, "TC4"); // TC4
            TC4Graph.AxisX.Add(CreateTimeAxis(true,true));
            ConfigureGraph(TC5Graph, "TC5"); // TC5
            TC5Graph.AxisX.Add(CreateTimeAxis());
            ConfigureGraph(TC6Graph, "TC6"); // TC6
            TC6Graph.AxisX.Add(CreateTimeAxis());
            ConfigureGraph(TC7Graph, "TC7"); // TC7
            TC7Graph.AxisX.Add(CreateTimeAxis());
            ConfigureGraph(TC8Graph, "TC8"); // TC8
            TC8Graph.AxisX.Add(CreateTimeAxis(true, true));

            // Onglet Oven
            ConfigureGraph(OvenGraph, "Temperature (°C)"); // Oven Graph
            OvenGraph.AxisX.Add(CreateTimeAxis(true, true));
            OvenGraph.Series = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Temperature",
                    Values = new ChartValues<ObservablePoint> { },
                    Stroke = new SolidColorBrush(defaultBlue),
                    Fill = new SolidColorBrush(Color.FromArgb(20, 79, 195, 255)),
                    ScalesYAt = 0,
                    PointGeometry = null,
                },
                new LineSeries
                {
                    Title = "Command",
                    Values = new ChartValues<ObservablePoint>(),
                    Stroke = new SolidColorBrush(defaultBlue),
                    StrokeDashArray = new DoubleCollection { 5, 2 }, // Pointillé
                    Fill = Brushes.Transparent,
                    ScalesYAt = 0,
                    PointGeometry = null,
                    LineSmoothness = 0,
                },
                new LineSeries
                {
                    Title = "State",
                    Values = new ChartValues<ObservablePoint>(),
                    Stroke = new SolidColorBrush(defaultRed),
                    Fill = Brushes.Transparent,
                    ScalesYAt = 1,
                    PointGeometry = null,
                    LineSmoothness = 0,
                },
            };
            OvenGraph.AxisY.Add(new Axis
            {
                Title = "\nState (ON/OFF)",
                FontSize = 14,
                MinValue = 0,
                MaxValue = 1,
                FontFamily = new FontFamily("Segoe UI"),
                Foreground = Brushes.White,
                LabelFormatter = value => value.ToString(),
                Position = AxisPosition.RightTop,
                Separator = new LiveCharts.Wpf.Separator { StrokeThickness = 0 }
            });

            ConfigureGraph(WaterGraph, "Temperature (°C)"); // Oven Graph
            WaterGraph.AxisX.Add(CreateTimeAxis(true, true));
            WaterGraph.Series = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Temperature",
                    Values = new ChartValues<ObservablePoint> { },
                    Stroke = new SolidColorBrush(defaultBlue),
                    Fill = new SolidColorBrush(Color.FromArgb(20, 79, 195, 255)),
                    ScalesYAt = 0,
                    PointGeometry = null,
                },
                new LineSeries
                {
                    Title = "Command",
                    Values = new ChartValues<ObservablePoint>(),
                    Stroke = new SolidColorBrush(defaultBlue),
                    StrokeDashArray = new DoubleCollection { 5, 2 }, // Pointillé
                    Fill = Brushes.Transparent,
                    ScalesYAt = 0,
                    PointGeometry = null,
                    LineSmoothness = 0,
                },
                new LineSeries
                {
                    Title = "State",
                    Values = new ChartValues<ObservablePoint>(),
                    Stroke = new SolidColorBrush(defaultRed),
                    Fill = Brushes.Transparent,
                    ScalesYAt = 1,
                    PointGeometry = null,
                    LineSmoothness = 0,
                },
            };
            WaterGraph.AxisY.Add(new Axis
            {
                Title = "\nState (ON/OFF)",
                FontSize = 14,
                MinValue = 0,
                MaxValue = 1,
                FontFamily = new FontFamily("Segoe UI"),
                Foreground = Brushes.White,
                LabelFormatter = value => value.ToString(),
                Position = AxisPosition.RightTop,
                Separator = new LiveCharts.Wpf.Separator { StrokeThickness = 0 }
            });


            // Onglet Magnet

            ConfigureGraph(PolesGraph, "Temperature (°C)"); // Poles Graph
            PolesGraph.AxisX.Add(CreateTimeAxis(true, true));
            PolesGraph.Series = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Pole 1",
                    Values = new ChartValues<ObservablePoint> { },
                    Stroke = new SolidColorBrush(defaultBlue),
                    Fill = new SolidColorBrush(Color.FromArgb(20, 79, 195, 255)),
                    PointGeometry = null,
                },
                new LineSeries
                {
                    Title = "Pole 2",
                    Values = new ChartValues<ObservablePoint>(),
                    Stroke = new SolidColorBrush(defaultBlue),
                    Fill = new SolidColorBrush(Color.FromArgb(20, 79, 195, 255)),
                    PointGeometry = null,
                },
                new LineSeries
                {
                    Title = "Command",
                    Values = new ChartValues<ObservablePoint>(),
                    Stroke = new SolidColorBrush(defaultBlue),
                    StrokeDashArray = new DoubleCollection { 5, 2 }, // Pointillé
                    Fill = Brushes.Transparent,
                    PointGeometry = null,
                    LineSmoothness = 0,
                },
            };

            ConfigureGraph(ShimGradGraph, "Temperature (°C)"); // Poles Graph
            ShimGradGraph.AxisX.Add(CreateTimeAxis(true, true));
            ShimGradGraph.Series = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "SG 1",
                    Values = new ChartValues<ObservablePoint> { },
                    Stroke = new SolidColorBrush(defaultBlue),
                    Fill = new SolidColorBrush(Color.FromArgb(20, 79, 195, 255)),
                    PointGeometry = null,
                },
                new LineSeries
                {
                    Title = "SG 2",
                    Values = new ChartValues<ObservablePoint>(),
                    Stroke = new SolidColorBrush(defaultBlue),
                    Fill = new SolidColorBrush(Color.FromArgb(20, 79, 195, 255)),
                    PointGeometry = null,
                },
                new LineSeries
                {
                    Title = "Command",
                    Values = new ChartValues<ObservablePoint>(),
                    Stroke = new SolidColorBrush(defaultBlue),
                    StrokeDashArray = new DoubleCollection { 5, 2 }, // Pointillé
                    Fill = Brushes.Transparent,
                    PointGeometry = null,
                    LineSmoothness = 0,
                },
            };

        }
        private void Window_Loaded(object sender, RoutedEventArgs e) // all we need to load when the window opens
        {
            UpdateSafetyLimitMarker();
        }
        private void ConfigureGraph(CartesianChart chart, string title) // configure graph in observable point
        {
            chart.Series = new SeriesCollection
            {
                new LineSeries
                {
                    Title = title,
                    Values = new ChartValues<ObservablePoint> { },
                    Stroke = new SolidColorBrush(defaultBlue),
                    Fill = new SolidColorBrush(Color.FromArgb(20, 79, 195, 255)),
                    PointGeometry = null,
                }
            };
            chart.AxisY.Add(new Axis
            {
                Title = title + "\n ",
                FontSize = 14,
                MinValue = 0,
                MaxValue = 100,
                FontFamily = new FontFamily("Segoe UI"),
                Foreground = Brushes.White,
                Separator = new LiveCharts.Wpf.Separator { StrokeThickness = 0 }
            });
        }
        private Axis CreateTimeAxis(bool showLabels = false, bool showTitle = false) // Graph time axis
        {
            return new Axis
            {
                Foreground = Brushes.White,
                FontSize = 14,
                FontFamily = new FontFamily("Segoe UI"),
                Separator = new LiveCharts.Wpf.Separator { StrokeThickness = 0 },
                ShowLabels = showLabels,

                Title = showTitle ? "\nTime (s)" : null
            };
        }
        private void GraphAcquisition(object sender, EventArgs e) // All graph acquisition
        {
            // Culture for decimal separator ("," = FR or "." = US)
            CultureInfo culture = new CultureInfo("en-US"); // or "fr-FR" for French
            const int maxDataPoints = 10; // Maximum number of data points to display
            Random rand = new Random();
            int randomCurrent = rand.Next(10, 30);
            int randomPower = rand.Next(50, 150);
            int randomLaserTemp = rand.Next(30, 70);
            int randomTC1 = rand.Next(30, 70);
            int randomTC2 = rand.Next(30, 70);
            int randomTC3 = rand.Next(30, 70);
            int randomTC4 = rand.Next(30, 70);
            int randomTC5 = rand.Next(30, 70);
            int randomTC6 = rand.Next(30, 70);
            int randomTC7 = rand.Next(30, 70);
            int randomTC8 = rand.Next(30, 70);
            int randomOvenTemp = rand.Next(30, 70);
            int randomWaterTemp = rand.Next(30, 70);
            int randomPole1Temp = rand.Next(30, 70);
            int randomPole2Temp = rand.Next(30, 70);
            int randomShimGrad1Temp = rand.Next(30, 70);
            int randomShimGrad2Temp = rand.Next(30, 70);

            elapsedSeconds++;
            // LASER GRAPH
            if (LaserGraph.Series.Count > 0)
            {
                for (int i = 0; i < LaserGraph.Series.Count; i++)
                {
                    var series = LaserGraph.Series[i];
                    var values = (ChartValues<ObservablePoint>)series.Values;
                    if (values.Count > maxDataPoints)
                    {
                        values.RemoveAt(0);
                    }

                    if (i == 0)
                    {
                        values.Add(new ObservablePoint(elapsedSeconds, randomCurrent));
                        IReadLaser.Text = randomCurrent.ToString();
                    }
                    else if (i == 1)
                    {
                        values.Add(new ObservablePoint(elapsedSeconds, laserSlider.Value));
                    }
                    else if (i == 2)
                    {
                        values.Add(new ObservablePoint(elapsedSeconds, randomPower));
                        PReadLaser.Text = randomPower.ToString();

                    }
                    
                }
            }
            // TEMPERATURE LASER GRAPH
            if (TemperatureGraph.Series.Count > 0)
            {
                var series = TemperatureGraph.Series[0];
                var values = (ChartValues<ObservablePoint>)series.Values;
                if (values.Count > maxDataPoints)
                {
                    values.RemoveAt(0);
                }
                values.Add(new ObservablePoint(elapsedSeconds, randomLaserTemp));
                TReadLaser.Text = randomLaserTemp.ToString();

            }

            // TC MONITORING GRAPH
            var graphs = new List<CartesianChart>
            {
                TC1Graph,
                TC2Graph,
                TC3Graph,
                TC4Graph,
                TC5Graph,
                TC6Graph,
                TC7Graph,
                TC8Graph
            };


            foreach (var graph in graphs)
            {
                if (graph.Series.Count > 0)
                {
                    var series = (LineSeries)graph.Series[0];
                    var values = (ChartValues<ObservablePoint>)series.Values;

                    if (values.Count > maxDataPoints)
                        values.RemoveAt(0);

                    double randomValue = rand.Next(30, 70);
                    values.Add(new ObservablePoint(elapsedSeconds, randomValue));
                }
            }

            // OVEN GRAPH
            if (OvenGraph.Series.Count > 0)
            {
                for (int i = 0; i < OvenGraph.Series.Count; i++)
                {
                    var series = OvenGraph.Series[i];
                    var values = (ChartValues<ObservablePoint>)series.Values;
                    if (values.Count > maxDataPoints)
                    {
                        values.RemoveAt(0);
                    }
                    if (i == 0)
                    {
                        values.Add(new ObservablePoint(elapsedSeconds, randomOvenTemp));
                        TReadOven.Text = randomOvenTemp.ToString();
                    }
                    else if (i == 1)
                    {
                        values.Add(new ObservablePoint(elapsedSeconds, ovenSlider.Value));
                    }
                    else if (i == 2)
                    {
                        values.Add(new ObservablePoint(elapsedSeconds, isHeatOn ? 1 : 0));
                    }
                }
            }

            // WATER GRAPH
            if (WaterGraph.Series.Count > 0)
            {
                for (int i = 0; i < WaterGraph.Series.Count; i++)
                {
                    var series = WaterGraph.Series[i];
                    var values = (ChartValues<ObservablePoint>)series.Values;
                    if (values.Count > maxDataPoints)
                    {
                        values.RemoveAt(0);
                    }
                    if (i == 0)
                    {
                        values.Add(new ObservablePoint(elapsedSeconds, randomWaterTemp));
                        TReadWater.Text = randomWaterTemp.ToString();
                    }
                    else if (i == 1)
                    {
                        values.Add(new ObservablePoint(elapsedSeconds, waterSlider.Value));
                    }
                    else if (i == 2)
                    {
                        values.Add(new ObservablePoint(elapsedSeconds, isWaterPumpOn ? 1 : 0));
                    }
                }
            }


            // POLES GRAPH
            if (PolesGraph.Series.Count > 0)
            {
                for (int i = 0; i < PolesGraph.Series.Count; i++)
                {
                    var series = PolesGraph.Series[i];
                    var values = (ChartValues<ObservablePoint>)series.Values;
                    if (values.Count > maxDataPoints)
                    {
                        values.RemoveAt(0);
                    }
                    if (i == 0)
                    {
                        values.Add(new ObservablePoint(elapsedSeconds, randomPole1Temp));
                        TReadPole1.Text = randomPole1Temp.ToString();
                    }
                    else if (i == 1)
                    {
                        values.Add(new ObservablePoint(elapsedSeconds, randomPole2Temp));
                        TReadPole2.Text = randomPole2Temp.ToString();
                    }
                    else if (i == 2)
                    {
                        values.Add(new ObservablePoint(elapsedSeconds, polesSlider.Value));
                    }
                }
            }

            // SHIM GRADIENT GRAPH
            if (ShimGradGraph.Series.Count > 0)
            {
                for (int i = 0; i < ShimGradGraph.Series.Count; i++)
                {
                    var series = ShimGradGraph.Series[i];
                    var values = (ChartValues<ObservablePoint>)series.Values;
                    if (values.Count > maxDataPoints)
                    {
                        values.RemoveAt(0);
                    }
                    if (i == 0)
                    {
                        values.Add(new ObservablePoint(elapsedSeconds, randomShimGrad1Temp));
                        TReadShimGrad1.Text = randomShimGrad1Temp.ToString();
                    }
                    else if (i == 1)
                    {
                        values.Add(new ObservablePoint(elapsedSeconds, randomShimGrad2Temp));
                        TReadShimGrad2.Text = randomShimGrad2Temp.ToString();
                    }
                    else if (i == 2)
                    {
                        values.Add(new ObservablePoint(elapsedSeconds, shimGradSlider.Value));
                    }
                }
            }


            if (measurement)
            {
                // Save data into log file
                dataLogger.LogData("Time (s)", measurementTimer);
                dataLogger.LogData("Current Laser (A)", randomCurrent);
                dataLogger.LogData("Power Laser (W)", randomPower);
                dataLogger.LogData("Temperature Laser (°C)", randomLaserTemp);
                dataLogger.LogData("TC1 (°C)", randomTC1);
                dataLogger.LogData("TC2 (°C)", randomTC2);
                dataLogger.LogData("TC3 (°C)", randomTC3);
                dataLogger.LogData("TC4 (°C)", randomTC4);
                dataLogger.LogData("TC5 (°C)", randomTC5);
                dataLogger.LogData("TC6 (°C)", randomTC6);
                dataLogger.LogData("TC7 (°C)", randomTC7);
                dataLogger.LogData("TC8 (°C)", randomTC8);
                dataLogger.LogData("Temperature Oven (°C)", randomOvenTemp);
                dataLogger.LogData("Temperature Water (°C)", randomWaterTemp);
                dataLogger.LogData("Temperature Pole 1 (°C)", randomPole1Temp);
                dataLogger.LogData("Temperature Pole 2 (°C)", randomPole2Temp);
                dataLogger.LogData("Temperature Shim Gradient 1 (°C)", randomShimGrad1Temp);
                dataLogger.LogData("Temperature Shim Gradient 2 (°C)", randomShimGrad2Temp);
                dataLogger.SaveToFile();

                measurementTimer++;
                timerTextBlock.Text = TimeSpan.FromSeconds(measurementTimer).ToString(@"hh\:mm\:ss");
            }
        }
        private void UpdateThermalImage(byte[] image) // Display the thermal image
        {
            int width = 80;
            int height = 60;
            int stride = width * 3; // 3 canaux (RGB)
            
            Dispatcher.Invoke(() =>
            {
                if (thermalBitmap == null)
                {
                    thermalBitmap = new WriteableBitmap(width, height, 96, 96, PixelFormats.Rgb24, null);
                    ThermalImage.Source = thermalBitmap;
                }

                thermalBitmap.WritePixels(new Int32Rect(0, 0, width, height), image, stride, 0);
            });
        }
        private void ThermalImage_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (ThermalImage.Source is WriteableBitmap bitmap)
            {
                Point clickPosition = e.GetPosition(ThermalImage);

                int pixelX = (int)(clickPosition.X * (80.0 / ThermalImage.ActualWidth));
                int pixelY = (int)(clickPosition.Y * (60.0 / ThermalImage.ActualHeight));

                pixelX = Math.Max(0, Math.Min(pixelX, 79));
                pixelY = Math.Max(0, Math.Min(pixelY, 59));

                byte[] regionOfInterest = { (byte)(pixelX-1), (byte)(pixelY-1), (byte)pixelX, (byte)pixelY };

                
                cameraManager.ti.SetSpotmeterConfig(regionOfInterest);

                cameraManager.ti.GetStatistics(out int[] spotmeterStatistics,
                                 out int[] temperatures,
                                 out byte resolution,
                                 out byte ffcStatus,
                                 out bool[] temperatureWarning);

                double temperatureCelsius = (spotmeterStatistics[0] / 10.0) - 273.15;

                TReadPixel.Text = temperatureCelsius.ToString("F1");

            }
        }
        protected override void OnClosed(EventArgs e) // Disconnect the camera when we close the window
        {
            base.OnClosed(e);
            cameraManager.Disconnect();
        }
        private void StartButton_Click(object sender, RoutedEventArgs e) // Start the measurmenent
        {
            // Logger Initialization
            dataLogger = new Logger();

            measurement = true;
            measurementTimer = 0;
        }
        private void StopButton_Click(object sender, RoutedEventArgs e) // Stop the measurement
        {
            measurement = false;
        }
        private void FanLaserButton_Click(object sender, RoutedEventArgs e) // Activate/Deactivate the fan
        {
            isFanOn = !isFanOn;

            if (isFanOn)
            {
                fanLaserButton.Content = "ON";
                fanLaserButton.Background = new SolidColorBrush(Color.FromRgb(0, 122, 204)); // Blue
            }
            else
            {
                fanLaserButton.Content = "OFF";
                fanLaserButton.Background = new SolidColorBrush(Color.FromRgb(62, 62, 66)); // Grey
            }
        }
        private void LaserButton_Click(object sender, RoutedEventArgs e) // Activate/Deactivate the laser
        {
            isLaserOn = !isLaserOn;

            if (isLaserOn)
            {
                laserButton.Content = "ON";
                laserButton.Background = new SolidColorBrush(Color.FromRgb(0, 122, 204)); // Blue
            }
            else
            {
                laserButton.Content = "OFF";
                laserButton.Background = new SolidColorBrush(Color.FromRgb(62, 62, 66)); // Grey
            }

        }
        private void HeatButton_Click(object sender, RoutedEventArgs e) // Activate/Deactivate the heat
        {
            isHeatOn = !isHeatOn;

            if (isHeatOn)
            {
                heatButton.Content = "ON";
                heatButton.Background = new SolidColorBrush(Color.FromRgb(0, 122, 204)); // Blue
            }
            else
            {
                heatButton.Content = "OFF";
                heatButton.Background = new SolidColorBrush(Color.FromRgb(62, 62, 66)); // Grey
            }

        }
        private void WaterPumpButton_Click(object sender, RoutedEventArgs e) // Activate/Deactivate the water pump
        {
            isWaterPumpOn = !isWaterPumpOn;

            if (isWaterPumpOn)
            {
                waterPumpButton.Content = "ON";
                waterPumpButton.Background = new SolidColorBrush(Color.FromRgb(0, 122, 204)); // Blue
            }
            else
            {
                waterPumpButton.Content = "OFF";
                waterPumpButton.Background = new SolidColorBrush(Color.FromRgb(62, 62, 66)); // Grey
            }

        }
        private void Control_Safe_Limit(object sender, RoutedPropertyChangedEventArgs<double> e) // Control if the slider exceed the safe limit
        {
            Slider slider = sender as Slider;

            if (slider.Value > SafetyLimit)
            {
                var result = MessageBox.Show(
                    "You are exceeding the laser safety limit!",
                    "Warning",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                slider.Value = SafetyLimit;
            }
        }
        private void SafetyLimitTextBox_KeyDown(object sender, KeyEventArgs e) // Change the safety limit with the Enter key
        {
            if (e.Key == Key.Enter) // Verify if it's the Enter key
            {
                if (double.TryParse(safetyLimitTextBox.Text, out double newLimit))
                {
                    if (newLimit >= 0 && newLimit <= 40)
                    {
                        SafetyLimit = newLimit;
                        UpdateSafetyLimitMarker();
                        if (laserSlider.Value > SafetyLimit)
                        {
                            laserSlider.Value = SafetyLimit;
                        }
                        safetyLimitTextBox.Text = SafetyLimit.ToString("F1");
                    }
                    else
                    {
                        MessageBox.Show(
                            "The safety limit must be between 0 and 40 [A].",
                            "Invalid value",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);

                        // Reset the value
                        safetyLimitTextBox.Text = SafetyLimit.ToString("F1");
                    }
                }
            }
        }
        private void LaserTextBox_KeyDown(object sender, KeyEventArgs e) // Change the laser current with the Enter key
        {
            if (e.Key == Key.Enter) // Verify if it's the Enter key
            {
                if (double.TryParse(laserCurrentTextBox.Text, out double newLaserCurrent))
                {
                    if (newLaserCurrent >= 0 && newLaserCurrent <= 40)
                    {
                        laserSlider.Value = newLaserCurrent;

                    }
                    else
                    {
                        MessageBox.Show(
                            "The laser current must be between 0 and 40 [A].",
                            "Invalid value",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);

                        // Reset the textbox to the current value
                        laserCurrentTextBox.Text = laserSlider.Value.ToString("F1");
                    }
                }
            }
        }
        private void OvenTextBox_KeyDown(object sender, KeyEventArgs e) // Change the oven temperature with the Enter key
        {
            if (e.Key == Key.Enter) // Verify if it's the Enter key
            {
                if (double.TryParse(ovenTempTextBox.Text, out double newOvenTemp))
                {
                    if (newOvenTemp >= 0 && newOvenTemp <= 100)
                    {
                        ovenSlider.Value = newOvenTemp;

                    }
                    else
                    {
                        MessageBox.Show(
                            "The oven temperature must be between 0 and 100 °C.",
                            "Invalid value",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);

                        // Reset the textbox to the current value
                        ovenTempTextBox.Text = ovenSlider.Value.ToString("F1");
                    }
                }
            }
        }
        private void WaterTextBox_KeyDown(object sender, KeyEventArgs e) // Change the water temperature with the Enter key
        {
            if (e.Key == Key.Enter) // Verify if it's the Enter key
            {
                if (double.TryParse(waterTempTextBox.Text, out double newWaterTemp))
                {
                    if (newWaterTemp >= 0 && newWaterTemp <= 100)
                    {
                        waterSlider.Value = newWaterTemp;

                    }
                    else
                    {
                        MessageBox.Show(
                            "The water cooling temperature must be between 0 and 100 °C.",
                            "Invalid value",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);

                        // Reset the textbox to the current value
                        waterTempTextBox.Text = waterSlider.Value.ToString("F1");
                    }
                }
            }
        }
        private void PolesTextBox_KeyDown(object sender, KeyEventArgs e) // Change the water temperature with the Enter key
        {
            if (e.Key == Key.Enter) // Verify if it's the Enter key
            {
                if (double.TryParse(polesTempTextBox.Text, out double newPolesTemp))
                {
                    if (newPolesTemp >= 0 && newPolesTemp <= 100)
                    {
                        polesSlider.Value = newPolesTemp;

                    }
                    else
                    {
                        MessageBox.Show(
                            "The water cooling temperature must be between 0 and 100 °C.",
                            "Invalid value",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);

                        // Reset the textbox to the current value
                        polesTempTextBox.Text = polesSlider.Value.ToString("F1");
                    }
                }
            }
        }
        private void ShimGradTextBox_KeyDown(object sender, KeyEventArgs e) // Change the water temperature with the Enter key
        {
            if (e.Key == Key.Enter) // Verify if it's the Enter key
            {
                if (double.TryParse(shimGradTempTextBox.Text, out double newShimGradTemp))
                {
                    if (newShimGradTemp >= 0 && newShimGradTemp <= 100)
                    {
                        shimGradSlider.Value = newShimGradTemp;

                    }
                    else
                    {
                        MessageBox.Show(
                            "The water cooling temperature must be between 0 and 100 °C.",
                            "Invalid value",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);

                        // Reset the textbox to the current value
                        shimGradTempTextBox.Text = shimGradSlider.Value.ToString("F1");
                    }
                }
            }
        }
        private void TC_KeyDown(object sender, KeyEventArgs e) // Change the Y axis of the TC graph
        {
            if (e.Key == Key.Enter) // Verify if it's the Enter key
            {
                TextBox textBox = sender as TextBox;
                if (textBox != null && textBox.Tag != null)
                {
                    string graphName = textBox.Tag.ToString(); // Récupère le nom du graphique
                    string newTitle = textBox.Text; // Récupère le nouveau titre saisi

                    // Met à jour l'axe Y du bon graphique
                    switch (graphName)
                    {
                        case "TC1":
                            if (TC1Graph.AxisY.Count > 0)
                                TC1Graph.AxisY[0].Title = newTitle;
                            break;
                        case "TC2":
                            if (TC2Graph.AxisY.Count > 0)
                                TC2Graph.AxisY[0].Title = newTitle;
                            break;
                        case "TC3":
                            if (TC3Graph.AxisY.Count > 0)
                                TC3Graph.AxisY[0].Title = newTitle;
                            break;
                        case "TC4":
                            if (TC4Graph.AxisY.Count > 0)
                                TC4Graph.AxisY[0].Title = newTitle;
                            break;
                        case "TC5":
                            if (TC5Graph.AxisY.Count > 0)
                                TC5Graph.AxisY[0].Title = newTitle;
                            break;
                        case "TC6":
                            if (TC6Graph.AxisY.Count > 0)
                                TC6Graph.AxisY[0].Title = newTitle;
                            break;
                        case "TC7":
                            if (TC7Graph.AxisY.Count > 0)
                                TC7Graph.AxisY[0].Title = newTitle;
                            break;
                        case "TC8":
                            if (TC8Graph.AxisY.Count > 0)
                                TC8Graph.AxisY[0].Title = newTitle;
                            break;
                    }
                }
            }
        }
        private void FloatNumberValidationTextBox(object sender, TextCompositionEventArgs e) // Accept only numbers and decimal separator
        {
            TextBox textBox = sender as TextBox;
            string decimalSeparator = System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;

            string input = e.Text;
            if (input == "." || input == ",")
            {
                if (textBox.Text.Contains(decimalSeparator))
                {
                    e.Handled = true;
                    return;
                }
                input = decimalSeparator;
            }
            Regex regex = new Regex("[^0-9" + Regex.Escape(decimalSeparator) + "]");
            e.Handled = regex.IsMatch(input);
        }
        private void IntNumberValidationTextBox(object sender, TextCompositionEventArgs e) // Accept only int numbers
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }
        private void TextBox_DecimalManager(object sender, TextChangedEventArgs e) // Change the "." in "," if necessary
        {
            TextBox textBox = sender as TextBox;
            string decimalSeparator = System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;

            if (decimalSeparator == "," && textBox.Text.Contains("."))
            {
                int caretIndex = textBox.CaretIndex;
                textBox.Text = textBox.Text.Replace(".", ",");
                textBox.CaretIndex = caretIndex;
            }
        }
        private void UpdateSafetyLimitMarker() // Adjust the grey restricted zone when you change the safe limit
        {
            if (laserSlider == null)
                return;

            if (RestrictedZone == null)
            {
                RestrictedZone = laserSlider.Template.FindName("RestrictedZone", laserSlider) as Border;
            }
            if (safetyLimitMarker == null)
            {
                safetyLimitMarker = laserSlider.Template?.FindName("SafetyLimitMarker", laserSlider) as Thumb;
            }
            if (RestrictedZone == null || safetyLimitMarker == null)
                return;

            double thumbWidth = 20;
            double trackWidth = laserSlider.ActualWidth - thumbWidth;

            double position = (SafetyLimit / laserSlider.Maximum) * trackWidth;
            safetyLimitMarker.Margin = new Thickness(position + (thumbWidth / 2) - (safetyLimitMarker.Width / 2), 0, 0, 0);

            double restrictedZoneWidth = trackWidth - position;
            RestrictedZone.Margin = new Thickness(position + (thumbWidth / 2), 0, 0, 0);
            RestrictedZone.Width = Math.Max(restrictedZoneWidth + (thumbWidth / 2), 0);
        }
        private void SafetyLimitMarker_DragDelta(object sender, DragDeltaEventArgs e) // function to drag the safe limit marker with the mouse
        {
            double thumbWidth = 20;
            double trackWidth = laserSlider.ActualWidth - thumbWidth;

            double position = (SafetyLimit / laserSlider.Maximum) * trackWidth;
            position += e.HorizontalChange;

            position = Math.Max(0, Math.Min(trackWidth, position));

            SafetyLimit = (position / trackWidth) * laserSlider.Maximum;
            safetyLimitTextBox.Text = SafetyLimit.ToString("F1");

            UpdateSafetyLimitMarker();
        }
    }
    public class SliderConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length == 3
                && values[0] is double value
                && values[1] is double maximum
                && values[2] is double actualWidth)
            {
                double position = (value / maximum) * actualWidth;

                // Manage the width
                if (parameter as string == "Width")
                {
                    return position;
                }

                // Manage the margin
                if (parameter as string == "Margin")
                {
                    return new Thickness(0, 0, actualWidth - position, 0);
                }
            }
            return DependencyProperty.UnsetValue;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }



}

