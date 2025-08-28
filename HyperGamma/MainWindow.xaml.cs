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
using System.Threading;
using System.IO.Ports;
using System.Management;
using System.Text.RegularExpressions;
using System.Net.Sockets;
using System.ComponentModel;
using System.Windows.Media.Animation;
using static HyperGamma.Classes.dpp_qdc;

namespace HyperGamma
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        GammaDetectorWindow gammaDetectorWindow;
        public event PropertyChangedEventHandler PropertyChanged;
        public bool isGammaDetectorWindowOpen = false;
        public bool measurement = false;

        private ThermalCameraManager cameraManager;
        private WriteableBitmap thermalBitmap;
        
        private bool isLaserCoolingOn = false;
        private bool isLaserOn = false;
        private bool isOvenHeatOn = false;
        private bool isOvenPumpOn = false;
        private bool isWaterFanOn = false;
        private double SafetyLimit = 30.0;
        private Border RestrictedZone;
        private Thumb safetyLimitMarker;

        private bool isLaserModeApply = false;
        private bool isLaserLimitApply = false;
        private bool isLaserCurrentApply = false;
        private bool isOvenTempApply = false;
        private bool isWaterTempApply = false;
        private bool isPolesTempApply = false;
        private bool isShimTempApply = false;

        private string newLaserModeSetPoint = "PULSE";
        private float newLaserLimitSetPoint = 0;
        private float currentLaserLimitSetPoint = 0;
        private float newLaserCurrentSetPoint = 0;
        private float newOvenTempSetPoint = 0;
        private float newWaterTempSetPoint = 0;
        private float newPolesTempSetPoint = 0;
        private float newShimTempSetPoint = 0;

        private double _currentLaserCurrentSetPoint;
        public double currentLaserCurrentSetPoint
        {
            get => _currentLaserCurrentSetPoint;
            set
            {
                if (_currentLaserCurrentSetPoint != value)
                {
                    _currentLaserCurrentSetPoint = value;
                    OnPropertyChanged(nameof(currentLaserCurrentSetPoint));
                }
            }
        }

        private double _currentOvenTempSetPoint;
        public double currentOvenTempSetPoint
        {
            get => _currentOvenTempSetPoint;
            set
            {
                if (_currentOvenTempSetPoint != value)
                {
                    _currentOvenTempSetPoint = value;
                    OnPropertyChanged(nameof(currentOvenTempSetPoint));
                }
            }
        }

        private double _currentWaterTempSetPoint;
        public double currentWaterTempSetPoint
        {
            get => _currentWaterTempSetPoint;
            set
            {
                if (_currentWaterTempSetPoint != value)
                {
                    _currentWaterTempSetPoint = value;
                    OnPropertyChanged(nameof(currentWaterTempSetPoint));
                }
            }
        }

        private double _currentPolesTempSetPoint;
        public double currentPolesTempSetPoint
        {
            get => _currentPolesTempSetPoint;
            set
            {
                if (_currentPolesTempSetPoint != value)
                {
                    _currentPolesTempSetPoint = value;
                    OnPropertyChanged(nameof(currentPolesTempSetPoint));
                }
            }
        }

        private double _currentShimTempSetPoint;
        public double currentShimTempSetPoint
        {
            get => _currentShimTempSetPoint;
            set
            {
                if (_currentShimTempSetPoint != value)
                {
                    _currentShimTempSetPoint = value;
                    OnPropertyChanged(nameof(currentShimTempSetPoint));
                }
            }
        }

        
        protected void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));


        // Timers
        public DispatcherTimer GeneralClockTimer;
        private DispatcherTimer GraphTimer;
        private DispatcherTimer CommunicationTimer;


        private int graphTimer = 0;
        private int measurementTimer = 0;

        private GammaSCPI gammaCOMMS;
        private bool cameraConnected;

        private laserGPIB ldx36000;

        public Logger dataLogger;

        private ManagementEventWatcher deviceWatcher;

        private List<string> _lastPortList = new List<string>();
        private string _lastSelectedPort = null;

        // Colors
        private Brush blueStroke;
        private Brush blueFill;
        private Brush darkBlueStroke;
        private Brush darkBlueFill;
        private Brush greenStroke;
        private Brush greenFill;
        private Brush yellowStroke;
        private Brush yellowFill;
        private Brush orangeStroke;
        private Brush orangeFill;
        private Brush redStroke;
        private Brush redFill;
        private Brush pinkStroke;
        private Brush pinkFill;
        private Brush purpleStroke;
        private Brush purpleFill;
        private Brush textColorBrush;

        private Style greenButtonStyle;
        private Style redButtonStyle;

        private Dictionary<string, string> TCLabels = new Dictionary<string, string>
        {
            { "TC1", "TC1" },
            { "TC2", "TC2" },
            { "TC3", "TC3" },
            { "TC4", "TC4" },
            { "TC5", "TC5" },
            { "TC6", "TC6" },
            { "TC7", "TC7" },
            { "TC8", "TC8" },
        };

        private int thermalFrameCounter = 0;

        public MainWindow()
        {
            InitializeComponent();
            StartDeviceWatcher();
            DataContext = this;

            // Arduino Communication Initialization
            gammaCOMMS = new GammaSCPI();
            LoadAvailablePorts();

            // Laser Communication Initialization
            ldx36000 = new laserGPIB();
            ldx36000.Init();

            // Thermic Camera Initialization
            cameraManager = new ThermalCameraManager();
            cameraManager.ImageUpdated += UpdateThermalImage;
            cameraManager.Connect();

            // General Clock Timer Initialization
            GeneralClockTimer = new DispatcherTimer();
            GeneralClockTimer.Interval = TimeSpan.FromSeconds(1);
            GeneralClockTimer.Tick += General_Clock_Timer;

            // Timer for Graph Initialization
            GraphTimer = new DispatcherTimer();
            GraphTimer.Interval = TimeSpan.FromSeconds(1);
            GraphTimer.Tick += GraphAcquisition;
            GraphTimer.Start();

            // Timer for GUI Initialization
            CommunicationTimer = new DispatcherTimer();
            CommunicationTimer.Interval = TimeSpan.FromSeconds(0.1);
            CommunicationTimer.Tick += Communication_Timer;
            CommunicationTimer.Start();

            UpdateSafetyLimitMarker();

            // Colors           
            blueStroke = (Brush)this.Resources["myBlue"];
            var blue = ((SolidColorBrush)this.Resources["myBlue"]).Color;
            blueFill = new SolidColorBrush(Color.FromArgb(20, blue.R, blue.G, blue.B));
            blueFill.Freeze();

            darkBlueStroke = (Brush)this.Resources["myDarkBlue"];
            var darkBlue = ((SolidColorBrush)this.Resources["myDarkBlue"]).Color;
            darkBlueFill = new SolidColorBrush(Color.FromArgb(20, darkBlue.R, darkBlue.G, darkBlue.B));
            darkBlueFill.Freeze();

            greenStroke = (Brush)this.Resources["myGreen"];
            var green = ((SolidColorBrush)this.Resources["myGreen"]).Color;
            greenFill = new SolidColorBrush(Color.FromArgb(20, green.R, green.G, green.B));
            greenFill.Freeze();
            yellowStroke = (Brush)this.Resources["myYellow"];
            var yellow = ((SolidColorBrush)this.Resources["myYellow"]).Color;
            yellowFill = new SolidColorBrush(Color.FromArgb(20, yellow.R, yellow.G, yellow.B));
            yellowFill.Freeze();

            orangeStroke = (Brush)this.Resources["myOrange"];
            var orange = ((SolidColorBrush)this.Resources["myOrange"]).Color;
            orangeFill = new SolidColorBrush(Color.FromArgb(20, orange.R, orange.G, orange.B));
            orangeFill.Freeze();

            redStroke = (Brush)this.Resources["myRed"];
            var red = ((SolidColorBrush)this.Resources["myRed"]).Color;
            redFill = new SolidColorBrush(Color.FromArgb(20, red.R, red.G, red.B));
            redFill.Freeze();

            pinkStroke = (Brush)this.Resources["myPink"];
            var pink = ((SolidColorBrush)this.Resources["myPink"]).Color;
            pinkFill = new SolidColorBrush(Color.FromArgb(20, pink.R, pink.G, pink.B));
            pinkFill.Freeze();

            purpleStroke = (Brush)this.Resources["myPurple"];
            var purple = ((SolidColorBrush)this.Resources["myPurple"]).Color;
            purpleFill = new SolidColorBrush(Color.FromArgb(20, purple.R, purple.G, purple.B));
            purpleFill.Freeze();

            textColorBrush = (Brush)this.Resources["TextColor"];

            greenButtonStyle = (Style)FindResource("StartButtonStyle");
            redButtonStyle = (Style)FindResource("StopButtonStyle");

            // Onglet laser
            ConfigureGraph(LaserGraph, "Current (A)");
            LaserGraph.AxisX.Add(CreateTimeAxis());
            LaserGraph.Series = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Current",
                    Values = new ChartValues<ObservablePoint> { },
                    Stroke = yellowStroke,
                    Fill = yellowFill,
                    ScalesYAt = 0,
                    PointGeometry = null,
                    LineSmoothness = 0,
                },
                new LineSeries
                {
                    Title = "Command",
                    Values = new ChartValues<ObservablePoint>(),
                    Stroke = yellowStroke,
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
                    Stroke = greenStroke,
                    Fill =greenFill,
                    ScalesYAt = 1,
                    PointGeometry = null,
                    LineSmoothness = 0,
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
                Foreground = textColorBrush,
                LabelFormatter = value => value.ToString(),
                Position = AxisPosition.RightTop,
                Separator = new LiveCharts.Wpf.Separator { StrokeThickness = 0 }
            });
            ConfigureGraph(TemperatureGraph, "Temperature (°C)");
            TemperatureGraph.AxisX.Add(CreateTimeAxis(true, true));
            TemperatureGraph.Series = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "T_thorlabs",
                    Values = new ChartValues<ObservablePoint> { },
                    Stroke = blueStroke,
                    Fill = blueFill,
                    ScalesYAt = 0,
                    PointGeometry = null,
                    LineSmoothness = 0,
                },
                new LineSeries
                {
                    Title = "T_tc",
                    Values = new ChartValues<ObservablePoint>(),
                    Stroke = blueStroke,
                    Fill = blueFill,
                    ScalesYAt = 0,
                    PointGeometry = null,
                    LineSmoothness = 0,
                },
            };

            // Onglet monitoring
            ConfigureGraph(TC1Graph, "TC1"); // TC1
            TC1Graph.AxisX.Add(CreateTimeAxis());
            ConfigureGraph(TC2Graph, "TC2"); // TC2
            TC2Graph.AxisX.Add(CreateTimeAxis());
            ConfigureGraph(TC3Graph, "TC3"); // TC3
            TC3Graph.AxisX.Add(CreateTimeAxis());
            ConfigureGraph(TC4Graph, "TC4"); // TC4
            TC4Graph.AxisX.Add(CreateTimeAxis(true, true));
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
                    Stroke = blueStroke,
                    Fill = blueFill,
                    ScalesYAt = 0,
                    PointGeometry = null,
                    LineSmoothness = 0,
                },
                new LineSeries
                {
                    Title = "Command",
                    Values = new ChartValues<ObservablePoint>(),
                    Stroke = blueStroke,
                    StrokeDashArray = new DoubleCollection { 5, 2 }, // Pointillé
                    Fill = Brushes.Transparent,
                    ScalesYAt = 0,
                    PointGeometry = null,
                    LineSmoothness = 0,
                },
                new LineSeries
                {
                    Title = "Heat",
                    Values = new ChartValues<ObservablePoint>(),
                    Stroke = redStroke,
                    Fill = Brushes.Transparent,
                    ScalesYAt = 1,
                    PointGeometry = null,
                    LineSmoothness = 0,
                },
                new LineSeries
                {
                    Title = "Pump",
                    Values = new ChartValues<ObservablePoint>(),
                    Stroke = purpleStroke,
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
                Foreground = textColorBrush,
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
                    Stroke = blueStroke,
                    Fill = blueFill,
                    ScalesYAt = 0,
                    PointGeometry = null,
                    LineSmoothness = 0,
                },
                new LineSeries
                {
                    Title = "Command",
                    Values = new ChartValues<ObservablePoint>(),
                    Stroke = blueStroke,
                    StrokeDashArray = new DoubleCollection { 5, 2 }, // Pointillé
                    Fill = Brushes.Transparent,
                    ScalesYAt = 0,
                    PointGeometry = null,
                    LineSmoothness = 0,
                },
                new LineSeries
                {
                    Title = "Fan",
                    Values = new ChartValues<ObservablePoint>(),
                    Stroke = pinkStroke,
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
                Foreground = textColorBrush,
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
                    Stroke = blueStroke,
                    Fill = blueFill,
                    PointGeometry = null,
                    LineSmoothness = 0,
                },
                new LineSeries
                {
                    Title = "Pole 2",
                    Values = new ChartValues<ObservablePoint>(),
                    Stroke = blueStroke,
                    Fill = blueFill,
                    PointGeometry = null,
                    LineSmoothness = 0,
                },
                new LineSeries
                {
                    Title = "Command",
                    Values = new ChartValues<ObservablePoint>(),
                    Stroke = blueStroke,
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
                    Stroke = blueStroke,
                    Fill = blueFill,
                    PointGeometry = null,
                    LineSmoothness = 0,
                },
                new LineSeries
                {
                    Title = "SG 2",
                    Values = new ChartValues<ObservablePoint>(),
                    Stroke = blueStroke,
                    Fill = blueFill,
                    PointGeometry = null,
                    LineSmoothness = 0,
                },
                new LineSeries
                {
                    Title = "Command",
                    Values = new ChartValues<ObservablePoint>(),
                    Stroke = blueStroke,
                    StrokeDashArray = new DoubleCollection { 5, 2 }, // Pointillé
                    Fill = Brushes.Transparent,
                    PointGeometry = null,
                    LineSmoothness = 0,
                },
            };

            // Animation
            bool notAnimate = true;
            LaserGraph.DisableAnimations = notAnimate;
            TemperatureGraph.DisableAnimations = notAnimate;
            TC1Graph.DisableAnimations = notAnimate;
            TC2Graph.DisableAnimations = notAnimate;
            TC3Graph.DisableAnimations = notAnimate;
            TC4Graph.DisableAnimations = notAnimate;
            TC5Graph.DisableAnimations = notAnimate;
            TC6Graph.DisableAnimations = notAnimate;
            TC7Graph.DisableAnimations = notAnimate;
            TC8Graph.DisableAnimations = notAnimate;
            OvenGraph.DisableAnimations = notAnimate;
            WaterGraph.DisableAnimations = notAnimate;
            PolesGraph.DisableAnimations = notAnimate;
            ShimGradGraph.DisableAnimations = notAnimate;
        }
        private void Window_Loaded(object sender, RoutedEventArgs e) // all we need to load when the window opens
        {
            var thumb = FindChild<Thumb>(laserSlider, "SafetyLimitMarker");
            if (thumb != null)
            {
                thumb.DragDelta += SafetyLimitMarker_DragDelta;
            }
            UpdateSafetyLimitMarker();
            gammaCOMMS.AddCmd($"OVEN:TC1 {double.Parse(ovenTempTextBox.Text):F1};" +
                              $"WTCOOL:TC1 {double.Parse(waterTempTextBox.Text):F1};" +
                              $"WTCOOL:TC2 {double.Parse(waterTempTextBox.Text):F1};" +
                              $"WTCOOL:TC3 {double.Parse(waterTempTextBox.Text):F1};" +
                              $"WTCOOL:TC4 {double.Parse(waterTempTextBox.Text):F1};" +
                              $"MGNT:TC1 {double.Parse(polesTempTextBox.Text):F1};" +
                              $"MGNT:TC2 {double.Parse(polesTempTextBox.Text):F1};" +
                              $"MGNT:TC3 {double.Parse(shimGradTempTextBox.Text):F1};" +
                              $"MGNT:TC4 {double.Parse(shimGradTempTextBox.Text):F1};");
            if (ldx36000.Connected)
            {
                ldx36000.QueueCommand("LAS:LDI " + laserCurrentTextBox.Text);
                ldx36000.QueueCommand("LAS:LIM:I " + safetyLimitTextBox.Text);
                LaserModeComboBox.SelectedItem = ldx36000.RB_laserMode;
            }
        }
        public void StartDeviceWatcher()
        {
            WqlEventQuery query = new WqlEventQuery("SELECT * FROM Win32_DeviceChangeEvent");
            deviceWatcher = new ManagementEventWatcher(query);
            deviceWatcher.EventArrived += (sender, args) =>
            {
                Dispatcher.Invoke(() =>
                {
                    LoadAvailablePorts(); // → Mise à jour dès qu’un port change
                });
            };
            deviceWatcher.Start();
        }
        private void LoadAvailablePorts()
        {
            string[] allPorts = SerialPort.GetPortNames();
            List<string> arduinoPorts = DetectArduinoPorts(allPorts);

            var sortedPorts = arduinoPorts.Concat(allPorts.Except(arduinoPorts)).ToList();

            // Vérifie si la liste a changé
            bool portsChanged = !_lastPortList.SequenceEqual(sortedPorts);

            if (!portsChanged)
                return; // Rien n'a changé → on ne fait rien

            // Mémorise la nouvelle liste
            _lastPortList = new List<string>(sortedPorts);

            // Mise à jour de la ComboBox uniquement si changement
            comboBoxPorts.ItemsSource = sortedPorts;

            if (arduinoPorts.Count > 0 && !gammaCOMMS.Connected)
            {
                comboBoxPorts.SelectedItem = arduinoPorts[0];
                gammaCOMMS.Init(comboBoxPorts.SelectedItem.ToString(), 115200);
                _lastSelectedPort = arduinoPorts[0];
            }
            else if (arduinoPorts.Count == 0)
            {
                comboBoxPorts.SelectedItem = null;
                _lastSelectedPort = null;
            }
        }
        private List<string> DetectArduinoPorts(string[] availablePorts)
        {
            var arduinoPorts = new List<string>();

            var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity");
            foreach (var device in searcher.Get())
            {
                string name = device["Name"]?.ToString() ?? "";

                if (name.Contains("COM") &&
                    (name.ToLower().Contains("arduino") ||
                     name.ToLower().Contains("usb serial") ||
                     name.ToLower().Contains("périphérique série usb") ||
                     name.ToLower().Contains("ch340") ||
                     name.ToLower().Contains("cp210")))
                {
                    var match = System.Text.RegularExpressions.Regex.Match(name, @"\(COM(\d+)\)");
                    if (match.Success)
                    {
                        string comPort = "COM" + match.Groups[1].Value;
                        if (availablePorts.Contains(comPort))
                        {
                            arduinoPorts.Add(comPort);
                        }
                    }
                }
            }

            return arduinoPorts;
        }
        protected override void OnClosed(EventArgs e) // Disconnect the camera when we close the window
        {
            if (gammaCOMMS.Connected)
            {
                gammaCOMMS.AddCmd("LAS:FAN 0;" +
                              "OVEN:HT 0;" +
                              "OVEN:HTP 0;" +
                              "WTCOOL:WTP1 0;" +
                              "WTCOOL:WTP2 0;" +
                              "WTCOOL:FAN 0;");
            }
            if (ldx36000.Connected)
            {
                ldx36000.QueueCommand("LAS:LDI 0");
                ldx36000.QueueCommand("LAS:OUT 0");
            }
            Thread.Sleep(100); // wait for the command to be send
            measurement = false;
            gammaCOMMS.Close();
            ldx36000.Closedown();
            deviceWatcher?.Stop();
            GeneralClockTimer?.Stop();
            GraphTimer?.Stop();
            CommunicationTimer?.Stop();
            base.OnClosed(e);

        }
        private void OpenGammaDetectorWindow(object sender, RoutedEventArgs e)
        {
            gammaDetectorWindow = new GammaDetectorWindow(this);
            gammaDetectorWindow.Show();
            isGammaDetectorWindowOpen = true;
        }
        private void ConfigureGraph(CartesianChart chart, string title) // configure graph in observable point
        {
            chart.Series = new SeriesCollection
            {
                new LineSeries
                {
                    Title = title,
                    Values = new ChartValues<ObservablePoint> { },
                    Stroke = blueStroke,
                    Fill = blueFill,
                    PointGeometry = null,
                    LineSmoothness = 0,
                }
            };
            chart.AxisY.Add(new Axis
            {
                Title = title + "\n ",
                FontSize = 14,
                MinValue = 0,
                MaxValue = 200,
                FontFamily = new FontFamily("Segoe UI"),
                Foreground = textColorBrush,
                Separator = new LiveCharts.Wpf.Separator { StrokeThickness = 0 }
            });
        }
        private Axis CreateTimeAxis(bool showLabels = false, bool showTitle = false) // Graph time axis
        {
            return new Axis
            {
                Foreground = (Brush)this.Resources["TextColor"],
                FontSize = 14,
                FontFamily = new FontFamily("Segoe UI"),
                Separator = new LiveCharts.Wpf.Separator { StrokeThickness = 0 },
                ShowLabels = showLabels,
                Title = showTitle ? "\nTime (s)" : null
            };
        }
        private void General_Clock_Timer(object sender, EventArgs e)
        {
            if ((measurement == false) && (gAcqrun == 0))
            {
                GeneralClockTimer.Stop();
                return;
            }
            measurementTimer++;
            timerTextBlock.Text = TimeSpan.FromSeconds(measurementTimer).ToString(@"hh\:mm\:ss");
            if (isGammaDetectorWindowOpen)
            {
                gammaDetectorWindow.updateTimerFromMain(timerTextBlock.Text);
            }
        }
        private async void Communication_Timer(object sender, EventArgs e)
        {
            if (isLaserCoolingOn)
            {
                laserButton.IsEnabled = true;
                laserButton.Opacity = 1;
            }
            else
            {
                laserButton.IsEnabled = false;
                laserButton.Opacity = 0.4;
            }
            if (ldx36000.Connected)
            {
                LaserActive.LedColor = Colors.Green;

                // Check if the laser is active
                if (ldx36000.RB_laserOut == "1")
                {
                    isLaserOn = true;
                    laserButton.Content = "ON";
                    laserButton.Background = (Brush)this.Resources["myDarkBlue"];
                    LaserActive.LedColor = Colors.Green;
                }
                else if (ldx36000.RB_laserOut == "0")
                {
                    isLaserOn = false;
                    laserButton.Content = "OFF";
                    laserButton.Background = (Brush)this.Resources["GreyBackground"];
                    LaserActive.LedColor = Colors.Red;
                }

                // Check if the Laser Current is correctly set
                if (float.Parse(ldx36000.RB_laserCurrentSetpoint) == newLaserCurrentSetPoint)
                {
                    currentLaserCurrentSetPoint = newLaserCurrentSetPoint;
                    isLaserCurrentApply = true;
                    applyLaserCurrentButton.Style = greenButtonStyle;
                }
                else
                {
                    isLaserCurrentApply = false;
                    applyLaserCurrentButton.Style = redButtonStyle;
                }

                // Check if the Laser Limit is correctly set
                if (float.Parse(ldx36000.RB_laserCurrentLimit) == newLaserLimitSetPoint)
                {
                    currentLaserLimitSetPoint = newLaserLimitSetPoint;
                    isLaserLimitApply = true;
                    applyLaserLimitButton.Style = greenButtonStyle;
                }
                else
                {
                    isLaserLimitApply = false;
                    applyLaserLimitButton.Style = redButtonStyle;
                }

                // Check if the Laser Mode is correctly set
                if (ldx36000.RB_laserMode == newLaserModeSetPoint)
                {
                    isLaserModeApply = true;
                    applyLaserModeButton.Style = greenButtonStyle;
                }
                else
                {
                    isLaserModeApply = false;
                    applyLaserModeButton.Style = redButtonStyle;
                }
            }
            else
            {
                LaserActive.LedColor = Colors.Red;
            }
            if (gammaCOMMS.Connected)
            {
                arduinoConnectedStatus.IsOn = true;

                float VPeltier_L = (5 * gammaCOMMS.data["LAS:PELT?"] / 4095);
                float IPeltier_L = gammaCOMMS.data["LAS:IPELT?"];
                float IFan_L = gammaCOMMS.data["LAS:IFAN?"];
                VReadPeltier_L.Text = VPeltier_L.ToString("F2");
                IReadPeltier_L.Text = IPeltier_L.ToString("F2");
                PReadPeltier_L.Text = (VPeltier_L * IPeltier_L).ToString("F2");
                IReadFan_L.Text = IFan_L.ToString("F2");


                float VPeltier_WC = (5 * gammaCOMMS.data["WTCOOL:PELT?"] / 4095);
                float IPeltier_WC = gammaCOMMS.data["WTCOOL:IPELT?"];
                float IFan_WC = gammaCOMMS.data["WTCOOL:IFAN?"];
                VReadPeltier_WC.Text = VPeltier_WC.ToString("F2");
                IReadPeltier_WC.Text = IPeltier_WC.ToString("F2");
                PReadPeltier_WC.Text = (VPeltier_WC * IPeltier_WC).ToString("F2");
                IReadFan_WC.Text = IFan_WC.ToString("F2");

                // Check if the laser fan is active
                if (gammaCOMMS.data["LAS:FAN?"] == 4095)
                {
                    isLaserCoolingOn = true;
                    LaserCoolingButton.Content = "ON";
                    LaserCoolingButton.Background = (Brush)this.Resources["myDarkBlue"];
                    LaserCoolingActive.LedColor = Colors.Green;
                }
                else if (gammaCOMMS.data["LAS:FAN?"] == 0)
                {
                    isLaserCoolingOn = false;
                    LaserCoolingButton.Content = "OFF";
                    LaserCoolingButton.Background = (Brush)this.Resources["GreyBackground"];
                    LaserCoolingActive.LedColor = Colors.Red;
                }

                // Check if the Oven heater is active
                if (gammaCOMMS.data["OVEN:HT?"] == 1)
                {
                    isOvenHeatOn = true;
                    OvenHeatButton.Content = "ON";
                    OvenHeatButton.Background = (Brush)this.Resources["myDarkBlue"];
                    OvenHeatActive.LedColor = Colors.Green;
                }
                else if (gammaCOMMS.data["OVEN:HT?"] == 0)
                {
                    isOvenHeatOn = false;
                    OvenHeatButton.Content = "OFF";
                    OvenHeatButton.Background = (Brush)this.Resources["GreyBackground"];
                    OvenHeatActive.LedColor = Colors.Red;
                }

                // Check if the Oven pump is active
                if (gammaCOMMS.data["OVEN:HTP?"] == 1)
                {
                    isOvenPumpOn = true;
                    OvenPumpButton.Content = "ON";
                    OvenPumpButton.Background = (Brush)this.Resources["myDarkBlue"];
                    OvenPumpActive.LedColor = Colors.Green;
                }
                else if (gammaCOMMS.data["OVEN:HTP?"] == 0)
                {
                    isOvenPumpOn = false;
                    OvenPumpButton.Content = "OFF";
                    OvenPumpButton.Background = (Brush)this.Resources["GreyBackground"];
                    OvenPumpActive.LedColor = Colors.Red;
                }

                // Check if the Oven Temperature is correctly set
                if (gammaCOMMS.data["OVEN:TC1?"] == newOvenTempSetPoint)
                {
                    currentOvenTempSetPoint = newOvenTempSetPoint;
                    isOvenTempApply = true;
                    applyOvenTempButton.Style = greenButtonStyle;
                }
                else
                {
                    isOvenTempApply = false;
                    applyOvenTempButton.Style = redButtonStyle;
                }

                // Check if the Water Fan is active
                if (gammaCOMMS.data["WTCOOL:FAN?"] == 4095)
                {
                    isWaterFanOn = true;
                    WaterFanButton.Content = "ON";
                    WaterFanButton.Background = (Brush)this.Resources["myDarkBlue"];
                    OvenCoolingActive.LedColor = Colors.Green;
                }
                else if (gammaCOMMS.data["WTCOOL:FAN?"] == 0)
                {
                    isWaterFanOn = false;
                    WaterFanButton.Content = "OFF";
                    WaterFanButton.Background = (Brush)this.Resources["GreyBackground"];
                    OvenCoolingActive.LedColor = Colors.Red;
                }

                // Check if the Water cooling temperature is correctly set
                if ((gammaCOMMS.data["WTCOOL:TC1?"] == newWaterTempSetPoint) && (gammaCOMMS.data["WTCOOL:TC2?"] == newWaterTempSetPoint))
                {
                    currentWaterTempSetPoint = newWaterTempSetPoint;
                    isWaterTempApply = true;
                    applyWaterTempButton.Style = greenButtonStyle;
                }
                else
                {
                    isWaterTempApply = false;
                    applyWaterTempButton.Style = redButtonStyle;
                }

                // Check if the Poles temperature is correctly set
                if ((gammaCOMMS.data["MGNT:TC1?"] == newPolesTempSetPoint) && (gammaCOMMS.data["MGNT:TC2?"] == newPolesTempSetPoint))
                {
                    currentPolesTempSetPoint = newPolesTempSetPoint;
                    isPolesTempApply = true;
                    applyPolesTempButton.Style = greenButtonStyle;
                }
                else
                {
                    isPolesTempApply = false;
                    applyPolesTempButton.Style = redButtonStyle;
                }

                // Check if the Shim Grad temperature is correctly set
                if ((gammaCOMMS.data["MGNT:TC3?"] == newShimTempSetPoint) && (gammaCOMMS.data["MGNT:TC4?"] == newShimTempSetPoint))
                {
                    currentShimTempSetPoint = newShimTempSetPoint;
                    isShimTempApply = true;
                    applyShimTempButton.Style = greenButtonStyle;
                }
                else
                {
                    isShimTempApply = false;
                    applyShimTempButton.Style = redButtonStyle;
                }

                // Check if the interlock is active
                if (gammaCOMMS.data["SAFE:INTLCK1?"] == 1)
                {
                    interlockStatus.IsOn = true;
                    ldx36000.QueueCommand("LAS:OUT 0");
                    isLaserOn = false;
                }
                else if (gammaCOMMS.data["SAFE:INTLCK1?"] == 0)
                {
                    interlockStatus.IsOn = false;
                }

                // Check TTL IN for laser
                if (gammaCOMMS.data["TTL:IN1?"] == 1 && enable_TTL1_IN.IsChecked == true)
                {
                    await Task.Delay(int.Parse(preDelayTTL1_IN.Text));
                    LaserButton_Click(null, null);
                }
            }
            else
            {
                arduinoConnectedStatus.IsOn = false;
            }
        }
        private void GraphAcquisition(object sender, EventArgs e) // All graph acquisition
        {
            // Culture for decimal separator ("," = FR or "." = US)
            CultureInfo culture = new CultureInfo("en-US"); // or "fr-FR" for French
            const int maxDataPoints = 120; // Maximum number of data points to display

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
                        LaserGraph.AxisX[0].MinValue = graphTimer - maxDataPoints;
                        LaserGraph.AxisX[0].MaxValue = graphTimer;
                    }
                    if (ldx36000.Connected)
                    {
                        if (i == 0)
                        {
                            values.Add(new ObservablePoint(graphTimer, float.Parse(ldx36000.RB_laserCurrentPhotoDiode)));
                            IReadLaser.Text = ldx36000.RB_laserCurrentPhotoDiode;
                        }
                        else if (i == 1)
                        {
                            values.Add(new ObservablePoint(graphTimer, currentLaserCurrentSetPoint));
                        }
                        else if (i == 2)
                        {

                            values.Add(new ObservablePoint(graphTimer, float.Parse(ldx36000.RB_laserPower)));
                        }
                    }
                }
            }


            // TEMPERATURE LASER GRAPH
            if (TemperatureGraph.Series.Count > 0)
            {
                for (int i = 0; i < TemperatureGraph.Series.Count; i++)
                {
                    var series = TemperatureGraph.Series[i];
                    var values = (ChartValues<ObservablePoint>)series.Values;
                    if (values.Count > maxDataPoints)
                    {
                        values.RemoveAt(0);
                        TemperatureGraph.AxisX[0].MinValue = graphTimer - maxDataPoints;
                        TemperatureGraph.AxisX[0].MaxValue = graphTimer;
                    }
                    if (i == 0)
                    {
                        if (ldx36000.Connected)
                        {
                            values.Add(new ObservablePoint(graphTimer, float.Parse(ldx36000.RB_laserTemperature)));
                            TReadLaserThorlabs.Text = ldx36000.RB_laserTemperature;
                        }
                    }
                    else if (i == 1)
                    {
                        if (gammaCOMMS.Connected)
                        {
                            values.Add(new ObservablePoint(graphTimer, gammaCOMMS.data["LAS:PT100?"]));
                            TReadLaserTC.Text = gammaCOMMS.data["LAS:PT100?"].ToString("F1");
                        }
                    }
                }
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

            var TC = new List<string>
            {
                "TC1",
                "TC2",
                "TC3",
                "TC4",
                "TC5",
                "TC6",
                "TC7",
                "TC8"
            };

            for (int i = 0; i < graphs.Count; i++)
            {
                var graph = graphs[i];
                string key = $"MONITOR:{TC[i]}?";

                if (graph.Series.Count > 0)
                {
                    var series = (LineSeries)graph.Series[0];
                    var values = (ChartValues<ObservablePoint>)series.Values;

                    if (values.Count > maxDataPoints)
                    {
                        values.RemoveAt(0);
                    }

                    if (gammaCOMMS.Connected)
                    {
                        if (gammaCOMMS.data.ContainsKey(key))
                        {
                            values.Add(new ObservablePoint(graphTimer, gammaCOMMS.data[key]));
                        }
                    }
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
                        OvenGraph.AxisX[0].MinValue = graphTimer - maxDataPoints;
                        OvenGraph.AxisX[0].MaxValue = graphTimer;
                    }
                    if (gammaCOMMS.Connected)
                    {
                        if (i == 0)
                        {
                            values.Add(new ObservablePoint(graphTimer, gammaCOMMS.data["OVEN:TC1?"]));
                            TReadOven.Text = gammaCOMMS.data["OVEN:TC1?"].ToString("F1");
                        }
                        else if (i == 1)
                        {
                            values.Add(new ObservablePoint(graphTimer, currentOvenTempSetPoint));
                        }
                        else if (i == 2)
                        {
                            values.Add(new ObservablePoint(graphTimer, isOvenHeatOn ? 1 : 0));
                        }
                        else if (i == 3)
                        {
                            values.Add(new ObservablePoint(graphTimer, isOvenPumpOn ? 1 : 0));
                        }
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
                        WaterGraph.AxisX[0].MinValue = graphTimer - maxDataPoints;
                        WaterGraph.AxisX[0].MaxValue = graphTimer;
                    }
                    if (gammaCOMMS.Connected)
                    {
                        if (i == 0)
                        {
                            values.Add(new ObservablePoint(graphTimer, gammaCOMMS.data["WTCOOL:TC1?"]));
                            TReadWater.Text = gammaCOMMS.data["WTCOOL:TC1?"].ToString("F1");
                        }
                        else if (i == 1)
                        {
                            values.Add(new ObservablePoint(graphTimer, currentWaterTempSetPoint));
                        }
                        else if (i == 2)
                        {
                            values.Add(new ObservablePoint(graphTimer, isWaterFanOn ? 1 : 0));
                        }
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
                        PolesGraph.AxisX[0].MinValue = graphTimer - maxDataPoints;
                        PolesGraph.AxisX[0].MaxValue = graphTimer;
                    }
                    if (gammaCOMMS.Connected)
                    {
                        if (i == 0)
                        {
                            values.Add(new ObservablePoint(graphTimer, gammaCOMMS.data["MGNT:TC1?"]));
                            TReadPole1.Text = gammaCOMMS.data["MGNT:TC1?"].ToString("F1");
                        }
                        else if (i == 1)
                        {
                            values.Add(new ObservablePoint(graphTimer, gammaCOMMS.data["MGNT:TC2?"]));
                            TReadPole2.Text = gammaCOMMS.data["MGNT:TC2?"].ToString("F1");
                        }
                        else if (i == 2)
                        {
                            values.Add(new ObservablePoint(graphTimer, currentPolesTempSetPoint));
                        }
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
                        ShimGradGraph.AxisX[0].MinValue = graphTimer - maxDataPoints;
                        ShimGradGraph.AxisX[0].MaxValue = graphTimer;
                    }
                    if (gammaCOMMS.Connected)
                    {
                        if (i == 0)
                        {
                            values.Add(new ObservablePoint(graphTimer, gammaCOMMS.data["MGNT:TC3?"]));
                            TReadShimGrad1.Text = gammaCOMMS.data["MGNT:TC3?"].ToString("F1");
                        }
                        else if (i == 1)
                        {
                            values.Add(new ObservablePoint(graphTimer, gammaCOMMS.data["MGNT:TC4?"]));
                            TReadShimGrad2.Text = gammaCOMMS.data["MGNT:TC4?"].ToString("F1");
                        }
                        else if (i == 2)
                        {
                            values.Add(new ObservablePoint(graphTimer, currentShimTempSetPoint));
                        }
                    }
                }
            }

            if ((gammaCOMMS.Connected) || (ldx36000.Connected))
            {
                graphTimer++;
            }

            if ((measurement) && (dataLogger.isFolderChosen == true))
            {
                SaveData();
            }
        }
        private void SaveData()
        {
            filenameTextBlock.Text = $" FILE NAME :  {dataLogger.runFileName}";
            if (gammaCOMMS.Connected)
            {
                // Save data into log file
                dataLogger.LogData("Time (s)", measurementTimer);
                if (ldx36000.Connected)
                {
                    dataLogger.LogData("Current Laser (A)", float.Parse(ldx36000.RB_laserCurrentPhotoDiode));
                    dataLogger.LogData("Power Laser (W)", float.Parse(ldx36000.RB_laserPower));
                    dataLogger.LogData("T (ThorLabs) Laser (°C)", float.Parse(ldx36000.RB_laserTemperature));
                }
                dataLogger.LogData("T (TC) Laser (°C)", gammaCOMMS.data["LAS:PT100?"]);
                dataLogger.LogData($"{TCLabels["TC1"]} (°C)", gammaCOMMS.data["MONITOR:TC1?"]);
                dataLogger.LogData($"{TCLabels["TC2"]} (°C)", gammaCOMMS.data["MONITOR:TC2?"]);
                dataLogger.LogData($"{TCLabels["TC3"]} (°C)", gammaCOMMS.data["MONITOR:TC3?"]);
                dataLogger.LogData($"{TCLabels["TC4"]} (°C)", gammaCOMMS.data["MONITOR:TC4?"]);
                dataLogger.LogData($"{TCLabels["TC5"]} (°C)", gammaCOMMS.data["MONITOR:TC5?"]);
                dataLogger.LogData($"{TCLabels["TC6"]} (°C)", gammaCOMMS.data["MONITOR:TC6?"]);
                dataLogger.LogData($"{TCLabels["TC7"]} (°C)", gammaCOMMS.data["MONITOR:TC7?"]);
                dataLogger.LogData($"{TCLabels["TC8"]} (°C)", gammaCOMMS.data["MONITOR:TC8?"]);
                dataLogger.LogData("Temperature Oven (°C)", gammaCOMMS.data["OVEN:TC1?"]);
                dataLogger.LogData("Temperature Water (°C)", gammaCOMMS.data["WTCOOL:TC1?"]);
                dataLogger.LogData("Temperature Pole 1 (°C)", gammaCOMMS.data["MGNT:TC1?"]);
                dataLogger.LogData("Temperature Pole 2 (°C)", gammaCOMMS.data["MGNT:TC2?"]);
                dataLogger.LogData("Temperature Shim Gradient 1 (°C)", gammaCOMMS.data["MGNT:TC3?"]);
                dataLogger.LogData("Temperature Shim Gradient 2 (°C)", gammaCOMMS.data["MGNT:TC4?"]);
                dataLogger.SaveToFile();
            }
        }
        private void UpdateThermalImage(byte[] image) // Display the thermal image
        {
            thermalFrameCounter++;
            if (thermalFrameCounter % 2 != 0)
                return; // I

            int width = 80;
            int height = 60;
            int stride = width * 3; // 3 canaux (RGB)

            float scale = 6f;
            float pushStrength = 1f;
            float pushGradStrength = 1f;

            byte[] upscaledImage = ThermalUpscaler.UpscaleImage(image, width, height, scale, pushStrength, pushGradStrength);
            int newWidth = (int)(width * scale);
            int newHeight = (int)(height * scale);
            int newstride = newWidth * 3;

            Dispatcher.Invoke(() =>
            {
                if (thermalBitmap == null)
                {
                    thermalBitmap = new WriteableBitmap(newWidth, newHeight, 96, 96, PixelFormats.Rgb24, null);
                    ThermalImage.Source = thermalBitmap;
                }

                thermalBitmap.WritePixels(new Int32Rect(0, 0, newWidth, newHeight), upscaledImage, newstride, 0);
            });
        }
        private void ThermalImage_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (cameraConnected)
            {
                if (ThermalImage.Source is WriteableBitmap bitmap)
                {
                    Point clickPosition = e.GetPosition(ThermalImage);

                    int pixelX = (int)(clickPosition.X * (80.0 / ThermalImage.ActualWidth));
                    int pixelY = (int)(clickPosition.Y * (60.0 / ThermalImage.ActualHeight));

                    pixelX = Math.Max(0, Math.Min(pixelX, 79));
                    pixelY = Math.Max(0, Math.Min(pixelY, 59));

                    byte[] regionOfInterest = { (byte)(pixelX - 1), (byte)(pixelY - 1), (byte)pixelX, (byte)pixelY };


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
            else
            {
                MessageBox.Show(
                            "The thermal camera is not connected.",
                            "Error",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                return;
            }
        }
        private void ConnectionButton(object sender, RoutedEventArgs e)
        {
            if (comboBoxPorts.SelectedItem == null)
            {
                MessageBox.Show("No port selected.",
                    "Invalide value",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }
            gammaCOMMS.Init(comboBoxPorts.SelectedItem.ToString(), 115200);
        }
        private void StartButton_Click(object sender, RoutedEventArgs e) // Start the measurmenent
        {
            // Logger Initialization
            dataLogger = new Logger();

            measurement = true;
            GeneralClockTimer.Start();

            if(isGammaDetectorWindowOpen)
            {
                gammaDetectorWindow.StartGammaMeasurement();
            }
        }
        private void StopButton_Click(object sender, RoutedEventArgs e) // Stop the measurement
        {
            measurement = false;
            measurementTimer = 0;
            GeneralClockTimer.Stop();
            if (isGammaDetectorWindowOpen)
            {
                gammaDetectorWindow.StopGammaMeasurement();
            }
        }
        private void LaserCoolingButton_Click(object sender, RoutedEventArgs e) // Activate/Deactivate the fan
        {
            if (gammaCOMMS.Connected)
            {
                if (!isLaserCoolingOn)
                {
                    gammaCOMMS.AddCmd("LAS:FAN 4095;LAS:PELT 4095");
                }
                else
                {
                    gammaCOMMS.AddCmd("LAS:FAN 0;LAS:PELT 0");
                    ldx36000.QueueCommand("LAS:OUT 0");
                }
            }
            else
            {
                MessageBox.Show(
                    "Arduino is not connected.",
                    "Device not connected",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }
        private void LaserButton_Click(object sender, RoutedEventArgs e) // Activate/Deactivate the laser
        {
            if (isLaserCoolingOn)
            {
                if (ldx36000.Connected)
                {
                    if ((!isLaserOn) && (gammaCOMMS.data["SAFE:INTLCK1?"] == 0))
                    {
                        ldx36000.QueueCommand("LAS:OUT 1");
                    }
                    else
                    {
                        ldx36000.QueueCommand("LAS:OUT 0");
                    }
                }
                else
                {
                    MessageBox.Show(
                        "LDX36000 is not connected.",
                        "Device not connected",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
                //else
                //{
                //    isLaserOn = !isLaserOn;
                //    if (isLaserOn)
                //    {
                //        laserButton.Content = "ON";
                //        laserButton.Background = (Brush)this.Resources["myDarkBlue"];
                //        LaserActive.LedColor = Colors.Green;
                //    }
                //    else
                //    {
                //        laserButton.Content = "OFF";
                //        laserButton.Background = (Brush)this.Resources["GreyBackground"];
                //        LaserActive.LedColor = Colors.Red;
                //    }
                //}
            }
        }
        private void LaserMode_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            isLaserModeApply = false;
            if (applyLaserModeButton != null)
            {
                var redButton = (Style)FindResource("StopButtonStyle");
                applyLaserModeButton.Style = redButton;
            }
        }
        private void ApplyLaserMode(object sender, RoutedEventArgs e)
        {
            if (!isLaserModeApply)
            {
                newLaserModeSetPoint = LaserModeComboBox.SelectedItem as string;
                if (ldx36000.Connected)
                {
                    if (!string.IsNullOrEmpty(newLaserModeSetPoint))
                    {
                        switch (newLaserModeSetPoint)
                        {
                            case "CW":
                                ldx36000.QueueCommand("LAS:MODE:CW");
                                break;
                            case "HPULSE":
                                ldx36000.QueueCommand("LAS:MODE:HPULSE");
                                break;
                            case "PULSE":
                                ldx36000.QueueCommand("LAS:MODE:PULSE");
                                break;
                            case "TRIG":
                                ldx36000.QueueCommand("LAS:MODE:TRIG");
                                break;
                            default:
                                Console.WriteLine("Mode inconnu sélectionné : " + newLaserModeSetPoint);
                                break;
                        }
                    }
                }
                else
                {
                    MessageBox.Show(
                        "LDX36000 is not connected.",
                        "Device not connected",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }
        }
        private void ApplyLaserLimit(object sender, RoutedEventArgs e)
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
                    if (!isLaserLimitApply)
                    {
                        newLaserLimitSetPoint = (float)Math.Round(float.Parse(safetyLimitTextBox.Text), 2);
                        if (ldx36000.Connected)
                        {
                            ldx36000.QueueCommand($"LAS:LIM:I {newLaserLimitSetPoint}");
                        }
                        else
                        {
                            MessageBox.Show(
                                "LDX36000 is not connected.",
                                "Device not connected",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                        }
                    }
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
        private void ApplyLaserCurrent(object sender, RoutedEventArgs e)
        {
            if (!isLaserCurrentApply)
            {
                newLaserCurrentSetPoint = (float)Math.Round(float.Parse(laserCurrentTextBox.Text), 2);
                if (ldx36000.Connected)
                {
                    ldx36000.QueueCommand($"LAS:LDI {newLaserCurrentSetPoint}");
                }
                else
                {
                    MessageBox.Show(
                        "LDX36000 is not connected.",
                        "Device not connected",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }
        }
        private void ApplyOvenTemp(object sender, RoutedEventArgs e)
        {
            if (!isOvenTempApply)
            {
                newOvenTempSetPoint = (float)Math.Round(float.Parse(ovenTempTextBox.Text), 2);
                if (gammaCOMMS.Connected)
                {
                    gammaCOMMS.AddCmd($"OVEN:TC1 {newOvenTempSetPoint}");
                }
                else
                {
                    MessageBox.Show(
                        "Arduino is not connected.",
                        "Device not connected",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }
        }
        private void ApplyWaterTemp(object sender, RoutedEventArgs e)
        {
            if (!isWaterTempApply)
            {
                newWaterTempSetPoint = (float)Math.Round(float.Parse(waterTempTextBox.Text), 2);
                if (gammaCOMMS.Connected)
                {
                    gammaCOMMS.AddCmd($"WTCOOL:TC1 {newWaterTempSetPoint};WTCOOL:TC2 {newWaterTempSetPoint};");
                }
                else
                {
                    MessageBox.Show(
                        "Arduino is not connected.",
                        "Device not connected",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }
        }
        private void ApplyPolesTemp(object sender, RoutedEventArgs e)
        {
            if (!isPolesTempApply)
            {
                newPolesTempSetPoint = (float)Math.Round(float.Parse(polesTempTextBox.Text), 2);
                if (gammaCOMMS.Connected)
                {
                    gammaCOMMS.AddCmd($"MGNT:TC1 {newPolesTempSetPoint};MGNT:TC2 {newPolesTempSetPoint};");
                }
                else
                {
                    MessageBox.Show(
                        "Arduino is not connected.",
                        "Device not connected",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }
        }
        private void ApplyShimTemp(object sender, RoutedEventArgs e)
        {
            if (!isShimTempApply)
            {
                newShimTempSetPoint = (float)Math.Round(float.Parse(shimGradTempTextBox.Text), 2);
                if (gammaCOMMS.Connected)
                {
                    gammaCOMMS.AddCmd($"MGNT:TC3 {newShimTempSetPoint};MGNT:TC4 {newShimTempSetPoint};");
                }
                else
                {
                    MessageBox.Show(
                        "Arduino is not connected.",
                        "Device not connected",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }
        }
        private void OvenHeatButton_Click(object sender, RoutedEventArgs e) // Activate/Deactivate the heat
        {
            if (gammaCOMMS.Connected)
            {
                if (!isOvenHeatOn)
                {
                    gammaCOMMS.AddCmd("OVEN:HT 1;");
                }
                else
                {
                    gammaCOMMS.AddCmd("OVEN:HT 0;");
                }
            }
            else
            {
                MessageBox.Show(
                    "Arduino is not connected.",
                    "Device not connected",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }
        private void OvenPumpButton_Click(object sender, RoutedEventArgs e) // Activate/Deactivate the pump
        {
            if (gammaCOMMS.Connected)
            {
                if (!isOvenPumpOn)
                {
                    gammaCOMMS.AddCmd("OVEN:HTP 1;");
                }
                else
                {
                    gammaCOMMS.AddCmd("OVEN:HTP 0;");
                }
            }
            else
            {
                MessageBox.Show(
                    "Arduino is not connected.",
                    "Device not connected",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }
        private void WaterFanButton_Click(object sender, RoutedEventArgs e) // Activate/Deactivate the water pump
        {
            if (gammaCOMMS.Connected)
            {
                if (!isWaterFanOn)
                {
                    gammaCOMMS.AddCmd("WTCOOL:FAN 4095");
                }
                else
                {
                    gammaCOMMS.AddCmd("WTCOOL:FAN 0;");
                }
            }
            else
            {
                MessageBox.Show(
                    "Arduino is not connected.",
                    "Device not connected",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
            //else
            //{
            //    isWaterFanOn = !isWaterFanOn;

            //    if (isWaterFanOn)
            //    {
            //        WaterFanButton.Content = "ON";
            //        WaterFanButton.Background = (Brush)this.Resources["myDarkBlue"];
            //        OvenCoolingActive.LedColor = Colors.Green;
            //    }
            //    else
            //    {
            //        WaterFanButton.Content = "OFF";
            //        WaterFanButton.Background = (Brush)this.Resources["GreyBackground"];
            //        OvenCoolingActive.LedColor = Colors.Red;
            //    }
            //}
        }
        private void ApplyTTL1_OUT_Click(object sender, RoutedEventArgs e)
        {
            if (gammaCOMMS.Connected)
            {
                gammaCOMMS.AddCmd($"TTL:OUT1:DELAY {preDelayTTL1_OUT.Text};" +
                                    $"TTL:OUT1:ON {pulseON_TTL1_OUT.Text};" +
                                    $"TTL:OUT1:OFF {pulseOFF_TTL1_OUT.Text};" +
                                    $"TTL:OUT1:NUM {numPulseTTL1_OUT.Text};" +
                                    $"TTL:OUT1:CPULSE {(continuousPulse_TTL1_OUT.IsChecked == true ? "1" : "0")};" +
                                    $"TTL:OUT1:CON {(continuousON_TTL1_OUT.IsChecked == true ? "1" : "0")};" +
                                    $"TTL:OUT1:ENABLE {(enable_TTL1_OUT.IsChecked == true ? "1" : "0")};");
            }
        }
        private void ApplyTTL2_OUT_Click(object sender, RoutedEventArgs e)
        {
            if (gammaCOMMS.Connected)
            {
                gammaCOMMS.AddCmd($"TTL:OUT2:DELAY {preDelayTTL2_OUT.Text};" +
                                    $"TTL:OUT2:ON {pulseON_TTL2_OUT.Text};" +
                                    $"TTL:OUT2:OFF {pulseOFF_TTL2_OUT.Text};" +
                                    $"TTL:OUT2:NUM {numPulseTTL2_OUT.Text};" +
                                    $"TTL:OUT2:CPULSE {(continuousPulse_TTL2_OUT.IsChecked == true ? "1" : "0")};" +
                                    $"TTL:OUT2:CON {(continuousON_TTL2_OUT.IsChecked == true ? "1" : "0")};" +
                                    $"TTL:OUT2:ENABLE {(enable_TTL2_OUT.IsChecked == true ? "1" : "0")};");
            }
        }
        private void ApplyTTL1_IN_Click(object sender, RoutedEventArgs e)
        {
            if (gammaCOMMS.Connected)
            {
                gammaCOMMS.AddCmd($"TTL:IN1:DELAY {preDelayTTL1_IN.Text};");
            }
        }
        private void ApplyTTL2_IN_Click(object sender, RoutedEventArgs e)
        {
            if (gammaCOMMS.Connected)
            {
                gammaCOMMS.AddCmd($"TTL:IN2:DELAY {preDelayTTL1_IN.Text};");
            }
        }
        private void Laser_Slider_Value_Changed(object sender, RoutedPropertyChangedEventArgs<double> e) // Control if the slider exceed the safe limit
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
        private void LaserLimitTextBox_KeyDown(object sender, KeyEventArgs e) // Change the safety limit with the Enter key
        {
            if (e.Key == Key.Enter) // Verify if it's the Enter key
            {
                if (float.TryParse(safetyLimitTextBox.Text, out float newLimit))
                {
                    if (newLimit >= 0 && newLimit <= 40)
                    {
                        SafetyLimit = newLimit;
                        newLaserLimitSetPoint = newLimit;
                        UpdateSafetyLimitMarker();
                        if (laserSlider.Value > SafetyLimit)
                        {
                            laserSlider.Value = SafetyLimit;
                        }
                        safetyLimitTextBox.Text = SafetyLimit.ToString("F1");
                        if ((!isLaserLimitApply) && (ldx36000.Connected))
                        {
                            ldx36000.QueueCommand("LAS:LIM:I " + SafetyLimit.ToString("F2"));
                        }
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
        private void LaserCurrentTextBox_KeyDown(object sender, KeyEventArgs e) // Change the laser current with the Enter key
        {
            if (e.Key == Key.Enter) // Verify if it's the Enter key
            {
                if (float.TryParse(laserCurrentTextBox.Text, out float newLaserCurrent))
                {
                    if (newLaserCurrent >= 0 && newLaserCurrent <= 40)
                    {
                        laserSlider.Value = newLaserCurrent;
                        newLaserCurrentSetPoint = newLaserCurrent;
                        if ((!isLaserCurrentApply) && (ldx36000.Connected))
                        {
                            ldx36000.QueueCommand("LAS:LDI " + float.Parse(laserCurrentTextBox.Text).ToString("F2"));
                        }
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
                if (float.TryParse(ovenTempTextBox.Text, out float newOvenTemp))
                {
                    if (newOvenTemp >= 0 && newOvenTemp <= 180)
                    {
                        ovenSlider.Value = newOvenTemp;
                        newOvenTempSetPoint = newOvenTemp;
                        if (gammaCOMMS.Connected)
                        {
                            gammaCOMMS.AddCmd($"OVEN:TC1 {newOvenTempSetPoint}");
                        }
                    }
                    else
                    {
                        MessageBox.Show(
                            "The oven temperature must be between 0 and 180 °C.",
                            "Invalid value",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);

                        // Reset the textbox to the current value
                        ovenTempTextBox.Text = ovenSlider.Value.ToString("F2");
                    }
                }
            }
        }
        private void WaterTextBox_KeyDown(object sender, KeyEventArgs e) // Change the water temperature with the Enter key
        {
            if (e.Key == Key.Enter) // Verify if it's the Enter key
            {
                if (float.TryParse(waterTempTextBox.Text, out float newWaterTemp))
                {
                    if (newWaterTemp >= 0 && newWaterTemp <= 180)
                    {
                        waterSlider.Value = newWaterTemp;
                        newWaterTempSetPoint = newWaterTemp;
                        if (gammaCOMMS.Connected)
                        {
                            gammaCOMMS.AddCmd($"WTCOOL:TC1 {newWaterTempSetPoint};WTCOOL:TC2 {newWaterTempSetPoint};");
                        }
                    }
                    else
                    {
                        MessageBox.Show(
                            "The water cooling temperature must be between 0 and 180 °C.",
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
                if (float.TryParse(polesTempTextBox.Text, out float newPolesTemp))
                {
                    if (newPolesTemp >= 0 && newPolesTemp <= 45)
                    {
                        polesSlider.Value = newPolesTemp;
                        newPolesTempSetPoint = newPolesTemp;
                        if (gammaCOMMS.Connected)
                        {
                            gammaCOMMS.AddCmd($"MGNT:TC1 {newPolesTempSetPoint};MGNT:TC2 {newPolesTempSetPoint};");
                        }
                    }
                    else
                    {
                        MessageBox.Show(
                            "The water cooling temperature must be between 0 and 45 °C.",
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
                if (float.TryParse(shimGradTempTextBox.Text, out float newShimGradTemp))
                {
                    if (newShimGradTemp >= 0 && newShimGradTemp <= 45)
                    {
                        shimGradSlider.Value = newShimGradTemp;
                        newShimTempSetPoint = newShimGradTemp;
                        if (gammaCOMMS.Connected)
                        {
                            gammaCOMMS.AddCmd($"MGNT:TC3 {newShimTempSetPoint};MGNT:TC4 {newShimTempSetPoint};");
                        }
                    }
                    else
                    {
                        MessageBox.Show(
                            "The water cooling temperature must be between 0 and 45 °C.",
                            "Invalid value",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);

                        // Reset the textbox to the current value
                        shimGradTempTextBox.Text = shimGradSlider.Value.ToString("F1");
                    }
                }
            }
        }
        private void TC_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                TextBox textBox = sender as TextBox;
                if (textBox != null && textBox.Tag != null)
                {
                    string graphName = textBox.Tag.ToString();
                    string newTitle = textBox.Text;

                    if (TCLabels.ContainsKey(graphName))
                        TCLabels[graphName] = newTitle;

                    switch (graphName)
                    {
                        case "TC1": if (TC1Graph.AxisY.Count > 0) TC1Graph.AxisY[0].Title = newTitle + "\n "; break;
                        case "TC2": if (TC2Graph.AxisY.Count > 0) TC2Graph.AxisY[0].Title = newTitle + "\n "; break;
                        case "TC3": if (TC3Graph.AxisY.Count > 0) TC3Graph.AxisY[0].Title = newTitle + "\n "; break;
                        case "TC4": if (TC4Graph.AxisY.Count > 0) TC4Graph.AxisY[0].Title = newTitle + "\n "; break;
                        case "TC5": if (TC5Graph.AxisY.Count > 0) TC5Graph.AxisY[0].Title = newTitle + "\n "; break;
                        case "TC6": if (TC6Graph.AxisY.Count > 0) TC6Graph.AxisY[0].Title = newTitle + "\n "; break;
                        case "TC7": if (TC7Graph.AxisY.Count > 0) TC7Graph.AxisY[0].Title = newTitle + "\n "; break;
                        case "TC8": if (TC8Graph.AxisY.Count > 0) TC8Graph.AxisY[0].Title = newTitle + "\n "; break;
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
        private void SafetyLimitTextChanged(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;

            isLaserLimitApply = false;
            if (applyLaserLimitButton != null)
            {
                var redButton = (Style)FindResource("StopButtonStyle");
                applyLaserLimitButton.Style = redButton;
            }
        }
        private void LaserCurrentTextChanged(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;

            isLaserCurrentApply = false;
            if (applyLaserCurrentButton != null)
            {
                var redButton = (Style)FindResource("StopButtonStyle");
                applyLaserCurrentButton.Style = redButton;
            }
        }
        private void OvenTempTextChanged(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;
            newOvenTempSetPoint = float.Parse(textBox.Text);
        }
        private void WaterTempTextChanged(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;
            newWaterTempSetPoint = float.Parse(textBox.Text);
        }
        private void PolesTempTextChanged(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;
            newPolesTempSetPoint = float.Parse(textBox.Text);
        }
        private void ShimTempTextChanged(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;
            newShimTempSetPoint = float.Parse(textBox.Text);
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
        public static T FindChild<T>(DependencyObject parent, string childName) where T : DependencyObject
        {
            if (parent == null) return null;

            int childrenCount = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < childrenCount; i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);

                if (child is T typedChild && (child as FrameworkElement)?.Name == childName)
                    return typedChild;

                var result = FindChild<T>(child, childName);
                if (result != null)
                    return result;
            }

            return null;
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

