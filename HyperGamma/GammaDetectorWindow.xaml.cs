using HyperGamma.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management.Instrumentation;
using System.Runtime.InteropServices;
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
using System.Windows.Threading;
using LiveCharts;
using LiveCharts.Wpf;
using LiveCharts.Defaults;
using static HyperGamma.Classes.CAENComm;
using static HyperGamma.Classes.CAENDigitizer;
using static HyperGamma.Classes.CAENDigitizerType;
using static HyperGamma.Classes.dpp_qdc;
using System.Data.Common;
using System.Xml.Linq;
using ScottPlot;
using ScottPlot.Colormaps;
using ScottPlot.TickGenerators;
using System.Collections;
using ScottPlot.Plottables;
using ScottPlot.WPF;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using Microsoft.WindowsAPICodePack.Dialogs;
using HarfBuzzSharp;
using System.Runtime.InteropServices.ComTypes;
using OpenTK.Graphics.ES10;
using System.Windows.Media.Animation;



namespace HyperGamma
{
    /// <summary>
    /// Interaction logic for GammaDetectorWindow.xaml
    /// </summary>
    public partial class GammaDetectorWindow : Window
    {
        private MainWindow mainWindow;

        string home_directory = @"C:\Users\Gamma_MRI";
        string configFile = "C:\\Users\\Gamma_MRI\\CAENDPP-QDC_Demo\\config.txt";
        string plotdata_file = "C:\\Users\\Gamma_MRI\\CAENDPP-QDC_Demo\\PlotData.txt";
        string plotwave_file = "C:\\Users\\Gamma_MRI\\CAENDPP-QDC_Demo\\PlotWave.txt";
        string dataDirectory = "";
        BinaryWriter binaryFile;
        bool binaryOpen;
        bool headerWritten;

        private static uint EventID = 0;

        private DispatcherTimer acqTimer;
        private StreamWriter csvFile;

        private List<ScottPlot.Plottables.BarPlot> barPlots;

        private Dictionary<int, bool> channelStates = new Dictionary<int, bool>();
        private Dictionary<int, bool> selectedChannels = new Dictionary<int, bool>();
        private Dictionary<uint, (double a, double b, double c)> calibrationData = new Dictionary<uint, (double, double, double)>();

        private Dictionary<uint, long> lastBinTimestamp = new Dictionary<uint, long>();
        private Dictionary<uint, List<double>> sumCountsDict = new Dictionary<uint, List<double>>();
        private Dictionary<uint, List<double>> timeBinsDict = new Dictionary<uint, List<double>>();
        private Dictionary<uint, int> binIteration = new Dictionary<uint, int>();
        private Dictionary<uint, double> previousSum = new Dictionary<uint, double>();


        // Colors
        private System.Windows.Media.Color blue;
        private Brush blueStroke;
        private Brush blueFill;
        private System.Windows.Media.Color green;
        private Brush greenStroke;
        private Brush greenFill;
        private System.Windows.Media.Color yellow;
        private Brush yellowStroke;
        private Brush yellowFill;
        private System.Windows.Media.Color red;
        private Brush redStroke;
        private Brush redFill;
        private Brush textColorBrush;
        private System.Windows.Media.Color textColor;
        private System.Windows.Media.Color darkBackground;

        public GammaDetectorWindow(MainWindow mainWindow)
        {
            InitializeComponent();
            this.mainWindow = mainWindow;
            DataContext = this;

            // Colors
            blueStroke = (Brush)this.Resources["myBlue"];
            blue = ((SolidColorBrush)this.Resources["myBlue"]).Color;
            blueFill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(20, blue.R, blue.G, blue.B));
            blueFill.Freeze();
            greenStroke = (Brush)this.Resources["myGreen"];
            green = ((SolidColorBrush)this.Resources["myGreen"]).Color;
            greenFill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(20, green.R, green.G, green.B));
            greenFill.Freeze();
            yellowStroke = (Brush)this.Resources["myYellow"];
            yellow = ((SolidColorBrush)this.Resources["myYellow"]).Color;
            yellowFill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(20, yellow.R, yellow.G, yellow.B));
            yellowFill.Freeze();
            redStroke = (Brush)this.Resources["myRed"];
            red = ((SolidColorBrush)this.Resources["myRed"]).Color;
            redFill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(20, red.R, red.G, red.B));
            redFill.Freeze();
            textColorBrush = (Brush)this.Resources["TextColor"];
            textColor = ((SolidColorBrush)this.Resources["TextColor"]).Color;
            darkBackground = ((SolidColorBrush)this.Resources["DarkBackground"]).Color;

            // Explicitly initialize DPPParams if not using the constructor approach
            gParams.DPPParams = new CAEN_DGTZ_DPP_QDC_Params_t(); // Initialize DPPParams
            gParams.DCoffset = new uint[MAX_CHANNELS]; // Initialize DCoffset array
            // Explicitly initialize DefaultTriggerThr (if needed)
            gParams.DefaultTriggerThr = new uint(); // Assign a default value for DefaultTriggerThr
            gParams.TriggerThreshold = new uint[MAX_CHANNELS];

            acqTimer = new DispatcherTimer();
            acqTimer.Interval = TimeSpan.FromMilliseconds(100);
            acqTimer.Tick += AcqTimer_Tick;

            int ret;
            // Set Parameters (default values or read from config file)
            ret = SetupParameters(ref gParams, configFile);
            if (ret < 0)
            {
                Debug.WriteLine("Error in setting parameters");
                Debug.WriteLine("Exiting...");
                return; // Exit if parameters setup fails
            }
            ret = SetupAcquisition();
            if (ret != 0)
            {
                Debug.WriteLine("Error during acquisition setup (ret = %d) .... Exiting\n", ret);
                digitizerConnectedStatus.IsOn = false;
                running = 0;
            }
            else
            {
                digitizerConnectedStatus.IsOn = true;
            }
        }
        protected override void OnClosed(EventArgs e)
        {
            if (gHistPlotFile != null)
            {
                gHistPlotFile.Close();
                gHistPlotFile = null;
            }
            if (gWavePlotFile != null)
            {
                gWavePlotFile.Close();
                gWavePlotFile = null;
            }
            gAcqrun = 0;
            gStopped = 1;
            gRestart = 1;
            mainWindow.isGammaDetectorWindowOpen = false;
        }
        private void AcqTimer_Tick(object sender, EventArgs e)
        {
            if (gAcqrun == 0)
                return;

            var ret = RunAcquisition(csvFile);
            if (ret != 0)
            {
                acqTimer.Stop();
            }
            PrintStatistics(REFRESH_RATE);
        }
        public void updateTimerFromMain(string time)
        {
            timerTextBlock.Text = time;
        }
        private int SetupParameters(ref BoardParameters ourparams, string fname)
        {
            int ret;
            SetDefaultParameters(ref ourparams); // Assuming SetDefaultParameters is already defined

            ret = LoadConfigurationFromFile(fname, ref ourparams); // Assuming LoadConfigurationFromFile is already defined
            return ret;
        }
        private void SetDefaultParameters(ref BoardParameters parameters)
        {
            int i;

            parameters.RecordLength = 200;
            parameters.PreTrigger = 100;
            parameters.ActiveChannel = 0;
            parameters.SaveBin = 1;
            parameters.SaveCSVFile = 0;
            parameters.NevAggr = 1;
            parameters.AcqMode = CAEN_DGTZ_DPP_AcqMode_t.CAEN_DGTZ_DPP_ACQ_MODE_List;
            parameters.DefaultTriggerThr = 10;
            parameters.FixedBaseline = 2100;
            parameters.PreGate = 20;
            parameters.BaselineMode = 2;
            parameters.TrgHoldOff = 10;
            parameters.TrgMode = 0;
            parameters.DisSelfTrigger = 0;
            parameters.TrgSmoothing = 0;
            parameters.ChargeSensitivity = 2;
            parameters.PulsePol = 1;
            parameters.EnChargePed = 0;
            parameters.DisTrigHist = 0;

            parameters.DPPParams.trgho = new int[MAX_X740_GROUP_SIZE];
            parameters.DPPParams.GateWidth = new int[MAX_X740_GROUP_SIZE];
            parameters.DPPParams.PreGate = new int[MAX_X740_GROUP_SIZE];
            parameters.DPPParams.FixedBaseline = new int[MAX_X740_GROUP_SIZE];
            parameters.DPPParams.DisTrigHist = new int[MAX_X740_GROUP_SIZE];
            parameters.DPPParams.DisSelfTrigger = new int[MAX_X740_GROUP_SIZE];
            parameters.DPPParams.BaselineMode = new int[MAX_X740_GROUP_SIZE];
            parameters.DPPParams.TrgMode = new int[MAX_X740_GROUP_SIZE];
            parameters.DPPParams.ChargeSensitivity = new int[MAX_X740_GROUP_SIZE];
            parameters.DPPParams.PulsePol = new int[MAX_X740_GROUP_SIZE];
            parameters.DPPParams.EnChargePed = new int[MAX_X740_GROUP_SIZE];
            parameters.DPPParams.TestPulsesRate = new int[MAX_X740_GROUP_SIZE];
            parameters.DPPParams.EnTestPulses = new int[MAX_X740_GROUP_SIZE];
            parameters.DPPParams.InputSmoothing = new int[MAX_X740_GROUP_SIZE];

            // Loop through DPPParams arrays
            for (i = 0; i < MAX_X740_GROUP_SIZE; ++i)
            {

                parameters.DPPParams.GateWidth[i] = 40;
                parameters.DPPParams.DisTrigHist[i] = (int)parameters.DisTrigHist;
                parameters.DPPParams.DisSelfTrigger[i] = (int)parameters.DisSelfTrigger;
                parameters.DPPParams.BaselineMode[i] = (int)parameters.BaselineMode;
                parameters.DPPParams.TrgMode[i] = (int)parameters.TrgMode;
                parameters.DPPParams.ChargeSensitivity[i] = (int)parameters.ChargeSensitivity;
                parameters.DPPParams.PulsePol[i] = (int)parameters.PulsePol;
                parameters.DPPParams.EnChargePed[i] = (int)parameters.EnChargePed;
                parameters.DPPParams.TestPulsesRate[i] = (int)parameters.TestPulsesRate;
                parameters.DPPParams.EnTestPulses[i] = (int)parameters.EnTestPulses;
                parameters.DPPParams.InputSmoothing[i] = (int)parameters.TrgSmoothing;
                parameters.DPPParams.BaselineMode[i] = (int)parameters.BaselineMode;
                parameters.DPPParams.InputSmoothing[i] = (int)parameters.TrgSmoothing;
                parameters.DPPParams.trgho[i] = (int)parameters.TrgHoldOff;
                parameters.DPPParams.FixedBaseline[i] = (int)parameters.FixedBaseline;
            }

            // Set DC offsets
            for (i = 0; i < MAX_X740_GROUP_SIZE; ++i)
                parameters.DCoffset[i] = 0x8000;

            // Set Trigger Thresholds
            for (i = 0; i < MAX_DPP_QDC_CHANNEL_SIZE; ++i)
            {
                parameters.TriggerThreshold[i] = parameters.DefaultTriggerThr;
            }
        }
        private int LoadConfigurationFromFile(string fname, ref BoardParameters parameters)
        {
            parameters.ConnectionType = CONNECTION_TYPE_AUTO;

            try
            {
                using (StreamReader reader = new StreamReader(fname))
                {
                    while (!reader.EndOfStream)
                    {
                        string line = reader.ReadLine()?.Trim();
                        if (string.IsNullOrEmpty(line) || line.StartsWith("#"))
                            continue;

                        string[] tokens = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                        if (tokens.Length == 0)
                            continue;

                        string key = tokens[0];

                        if (key == "AcquisitionMode")
                        {
                            string mode = tokens[1];
                            if (mode == "MIXED")
                                parameters.AcqMode = CAEN_DGTZ_DPP_AcqMode_t.CAEN_DGTZ_DPP_ACQ_MODE_Mixed;
                            else if (mode == "LIST")
                                parameters.AcqMode = CAEN_DGTZ_DPP_AcqMode_t.CAEN_DGTZ_DPP_ACQ_MODE_List;
                        }
                        else if (key == "ConnectionType")
                        {
                            string type = tokens[1];
                            if (type == "USB")
                                parameters.ConnectionType = CONNECTION_TYPE_USB;
                            else if (type == "OPT")
                                parameters.ConnectionType = CONNECTION_TYPE_OPT;
                        }
                        else if (key == "ConnectionLinkNum")
                            parameters.ConnectionLinkNum = uint.Parse(tokens[1]);
                        else if (key == "ConnectionConetNode")
                            parameters.ConnectionConetNode = uint.Parse(tokens[1]);
                        else if (key == "ConnectionVmeBaseAddress")
                            parameters.ConnectionVMEBaseAddress = Convert.ToUInt32(tokens[1], 16);
                        else if (key == "EnableCSV")
                        {
                            parameters.SaveCSVFile = uint.Parse(tokens[1]);
                            gSaveCSVFile = (int)parameters.SaveCSVFile;
                        }
                        else if (key == "TriggerThreshold")
                        {
                            int ch = int.Parse(tokens[1]);
                            parameters.TriggerThreshold[ch] = uint.Parse(tokens[2]);
                        }
                        else if (key == "RecordLength")
                            parameters.RecordLength = uint.Parse(tokens[1]);
                        else if (key == "PreTrigger")
                            parameters.PreTrigger = uint.Parse(tokens[1]);
                        else if (key == "ActiveChannel")
                            parameters.ActiveChannel = uint.Parse(tokens[1]);
                        else if (key == "BaselineMode")
                            parameters.BaselineMode = uint.Parse(tokens[1]);
                        else if (key == "TrgMode")
                            parameters.TrgMode = uint.Parse(tokens[1]);
                        else if (key == "TrgSmoothing")
                            parameters.TrgSmoothing = uint.Parse(tokens[1]);
                        else if (key == "TrgHoldOff")
                            parameters.TrgHoldOff = uint.Parse(tokens[1]);
                        else if (key == "FixedBaseline")
                            parameters.FixedBaseline = uint.Parse(tokens[1]);
                        else if (key == "PreGate")
                        {
                            int gr = int.Parse(tokens[1]);
                            parameters.DPPParams.PreGate[gr] = int.Parse(tokens[2]);
                        }
                        else if (key == "GateWidth")
                        {
                            int gr = int.Parse(tokens[1]);
                            parameters.DPPParams.GateWidth[gr] = int.Parse(tokens[2]);
                        }
                        else if (key == "DCoffset")
                        {
                            int ch = int.Parse(tokens[1]);
                            parameters.DCoffset[ch] = uint.Parse(tokens[2]);
                        }
                        else if (key == "ChargeSensitivity")
                            parameters.ChargeSensitivity = uint.Parse(tokens[1]);
                        else if (key == "NevAggr")
                            parameters.NevAggr = uint.Parse(tokens[1]);
                        else if (key == "SaveBin")
                            parameters.SaveBin = uint.Parse(tokens[1]);
                        else if (key == "ChannelTriggerMask")
                            parameters.ChannelTriggerMask = Convert.ToUInt64(tokens[1], 16);
                        else if (key == "PulsePolarity")
                            parameters.PulsePol = uint.Parse(tokens[1]);
                        else if (key == "EnableChargePedestal")
                            parameters.EnChargePed = uint.Parse(tokens[1]);
                        else if (key == "DisableTriggerHysteresis")
                            parameters.DisTrigHist = uint.Parse(tokens[1]);
                        else if (key == "DisableSelfTrigger")
                            parameters.DisSelfTrigger = uint.Parse(tokens[1]);
                        else if (key == "EnableTestPulses")
                            parameters.EnTestPulses = uint.Parse(tokens[1]);
                        else if (key == "TestPulsesRate")
                            parameters.TestPulsesRate = uint.Parse(tokens[1]);
                        else if (key == "DefaultTriggerThr")
                            parameters.DefaultTriggerThr = uint.Parse(tokens[1]);
                        else if (key == "EnableExtendedTimeStamp")
                            parameters.DPPParams.EnableExtendedTimeStamp = int.Parse(tokens[1]);
                    }
                }

                // Copie dans DPPParams
                for (int g = 0; g < MAX_X740_GROUP_SIZE; g++)
                {
                    parameters.DPPParams.DisTrigHist[g] = (int)parameters.DisTrigHist;
                    parameters.DPPParams.DisSelfTrigger[g] = (int)parameters.DisSelfTrigger;
                    parameters.DPPParams.BaselineMode[g] = (int)parameters.BaselineMode;
                    parameters.DPPParams.TrgMode[g] = (int)parameters.TrgMode;
                    parameters.DPPParams.ChargeSensitivity[g] = (int)parameters.ChargeSensitivity;
                    parameters.DPPParams.PulsePol[g] = (int)parameters.PulsePol;
                    parameters.DPPParams.EnChargePed[g] = (int)parameters.EnChargePed;
                    parameters.DPPParams.TestPulsesRate[g] = (int)parameters.TestPulsesRate;
                    parameters.DPPParams.EnTestPulses[g] = (int)parameters.EnTestPulses;
                    parameters.DPPParams.InputSmoothing[g] = (int)parameters.TrgSmoothing;
                    parameters.DPPParams.trgho[g] = (int)parameters.TrgHoldOff;
                    parameters.DPPParams.FixedBaseline[g] = (int)parameters.FixedBaseline;
                }

                return 0;
            }
            catch (Exception)
            {
                return -1;
            }
        }
        private int SetupAcquisition()
        {
            int ret;
            uint rom_version;
            uint rom_board_id;
            uint allocatedSize = 0;

            // Ferme toute connexion existante
            CAENDigitizer.CAEN_DGTZ_CloseDigitizer(gHandle);

            // Ouvre une nouvelle connexion
            if (gParams.ConnectionType == CONNECTION_TYPE_AUTO)
            {
                ret = CAENDigitizer.CAEN_DGTZ_OpenDigitizer(CAEN_DGTZ_ConnectionType.CAEN_DGTZ_USB,
                    (int)gParams.ConnectionLinkNum, (int)gParams.ConnectionConetNode, gParams.ConnectionVMEBaseAddress, out gHandle);
                if ((CAEN_DGTZ_ErrorCode)ret != CAEN_DGTZ_ErrorCode.CAEN_DGTZ_Success)
                {
                    ret = CAENDigitizer.CAEN_DGTZ_OpenDigitizer(CAEN_DGTZ_ConnectionType.CAEN_DGTZ_OpticalLink,
                        (int)gParams.ConnectionLinkNum, (int)gParams.ConnectionConetNode, gParams.ConnectionVMEBaseAddress, out gHandle);
                    if ((CAEN_DGTZ_ErrorCode)ret != CAEN_DGTZ_ErrorCode.CAEN_DGTZ_Success)
                    {
                        Debug.WriteLine("Can't open digitizer");
                        return -1;
                    }
                }
            }
            else
            {
                CAEN_DGTZ_ConnectionType connType = gParams.ConnectionType == CONNECTION_TYPE_USB
                    ? CAEN_DGTZ_ConnectionType.CAEN_DGTZ_USB
                    : CAEN_DGTZ_ConnectionType.CAEN_DGTZ_OpticalLink;
                ret = CAENDigitizer.CAEN_DGTZ_OpenDigitizer(connType,
                    (int)gParams.ConnectionLinkNum, (int)gParams.ConnectionConetNode, gParams.ConnectionVMEBaseAddress, out gHandle);
                if ((CAEN_DGTZ_ErrorCode)ret != CAEN_DGTZ_ErrorCode.CAEN_DGTZ_Success)
                {
                    Debug.WriteLine("Can't open digitizer");
                    return -1;
                }
            }

            // Récupère les infos de la carte
            ret = CAENDigitizer.CAEN_DGTZ_GetInfo(gHandle, out gBoardInfo);

            // Lecture du registre d’identification
            CAENDigitizer.CAEN_DGTZ_ReadRegister(gHandle, 0xF030, out rom_version);
            if ((rom_version & 0xFF) == 0x54)
            {
                CAENDigitizer.CAEN_DGTZ_ReadRegister(gHandle, 0xF034, out rom_board_id);
                switch (rom_board_id)
                {
                    case 0: gBoardInfo.ModelName = "V1740D"; break;
                    case 1: gBoardInfo.ModelName = "VX1740D"; break;
                    case 2: gBoardInfo.ModelName = "DT5740D"; break;
                    case 3: gBoardInfo.ModelName = "N6740D"; break;
                }
            }
            else
            {
                Debug.WriteLine($"This software is not appropriate for module {gBoardInfo.ModelName}");
                Debug.WriteLine("Exiting...");
                Environment.Exit(0);
            }

            Debug.WriteLine($"\nConnected to CAEN Digitizer Model {gBoardInfo.ModelName}");
            Debug.WriteLine($"ROC FPGA Release is {gBoardInfo.ROC_FirmwareRel}");
            Debug.WriteLine($"AMC FPGA Release is {gBoardInfo.AMC_FirmwareRel}\n");

            gEquippedChannels = gBoardInfo.Channels * 8;
            gEquippedGroups = gEquippedChannels / 8;

            /*
            gActiveChannel = gParams.ActiveChannel;
            if (gActiveChannel >= gEquippedChannels)
                gActiveChannel = gEquippedChannels - 1;
            */
            CAENDigitizer.CAEN_DGTZ_SWStopAcquisition(gHandle);

            ret = ConfigureDigitizer(gHandle, (int)gEquippedGroups, ref gParams);
            if (ret != 0)
            {
                Debug.WriteLine("Error during digitizer configuration");
                return -1;
            }

            Array.Clear(gExtendedTimeTag, 0, gExtendedTimeTag.Length);
            Array.Clear(gETT, 0, gETT.Length);
            Array.Clear(gCurrTimeTag, 0, gCurrTimeTag.Length);
            Array.Clear(gPrevTimeTag, 0, gPrevTimeTag.Length);

            if (gAcquisitionBufferAllocated == 0)
            {
                gAcquisitionBufferAllocated = 1;

                uint size1;
                ret = (int)CAENDigitizer.CAEN_DGTZ_MallocReadoutBuffer(gHandle, out gAcqBuffer, out size1);
                if (ret != 0)
                {
                    Debug.WriteLine($"Cannot allocate {size1} bytes for the acquisition buffer! Exiting...");
                    Environment.Exit(-1);
                }
                Debug.WriteLine($"Allocated {size1} bytes for readout buffer");

                uint allocatedSizeTmp = 0;
                ret = (int)CAENDigitizer.CAEN_DGTZ_MallocDPPEvents(gHandle, gEvent, out allocatedSizeTmp);
                if (ret != 0)
                {
                    Debug.WriteLine("Cannot allocate memory for events. Exiting...");
                    Environment.Exit(-1);
                }

                ret = (int)CAENDigitizer.CAEN_DGTZ_MallocDPPWaveforms(gHandle, out gWaveforms, out allocatedSize);
                if (ret != 0)
                {
                    Debug.WriteLine("Cannot allocate memory for waveforms. Exiting...");
                    Environment.Exit(-1);
                }

                gHisto = new uint[gEquippedChannels][];
                for (int i = 0; i < gEquippedChannels; i++)
                {
                    gHisto[i] = new uint[HISTO_NBIN];
                }
            }

            if (gStopped == 0)
            {
                for (int i = 0; i < gEquippedChannels; i++)
                {
                    Array.Clear(gHisto[i], 0, gHisto[i].Length);
                }
            }
            else
            {
                uint tmp;
                CAENDigitizer.CAEN_DGTZ_FreeReadoutBuffer(out gAcqBuffer);
                CAENDigitizer.CAEN_DGTZ_MallocReadoutBuffer(gHandle, out gAcqBuffer, out tmp);

                
            }

            for (int i = 0; i < gEquippedChannels; i++)
            {
                string filename = System.IO.Path.Combine(home_directory, WORKING_DIR, $"list_ch{i}.txt");

                if (gListFiles[i] == null)
                    gListFiles[i] = new StreamWriter(File.Create(filename));
            }

            return 0;
        }
        private int ConfigureDigitizer(int handle, int equippedGroups, ref BoardParameters parameters)
        {
            int ret = 0;
            uint groupMask = 0;

            // Reset Digitizer
            ret |= CAENDigitizer.CAEN_DGTZ_Reset(handle);

            // Build Group enable mask from channel trigger mask
            for (int i = 0; i < equippedGroups; i++)
            {
                byte mask = (byte)((parameters.ChannelTriggerMask >> (i * 8)) & 0xFF);
                ret |= CAENDigitizer.CAEN_DGTZ_SetChannelGroupMask(handle, (uint)i, mask);
                if (mask != 0)
                    groupMask |= (uint)(1 << i);
            }

            // Set Group enable mask
            ret |= CAENDigitizer.CAEN_DGTZ_SetGroupEnableMask(handle, groupMask);

            // Set self-trigger thresholds
            if (gBoardInfo.FormFactor == (uint)CAEN_DGTZ_BoardFormFactor_t.CAEN_DGTZ_VME64_FORM_FACTOR ||
                gBoardInfo.FormFactor == (uint)CAEN_DGTZ_BoardFormFactor_t.CAEN_DGTZ_VME64X_FORM_FACTOR)
            {
                for (uint i = 0; i < 64; i++)
                    ret |= CAENDigitizer.CAEN_DGTZ_SetChannelTriggerThreshold(handle, i, parameters.TriggerThreshold[i]);
            }
            else
            {
                for (uint i = 0; i < 32; i++)
                    ret |= CAENDigitizer.CAEN_DGTZ_SetChannelTriggerThreshold(handle, i, parameters.TriggerThreshold[i]);
            }

            // Disable group self trigger
            ret |= CAENDigitizer.CAEN_DGTZ_SetGroupSelfTrigger(handle, CAEN_DGTZ_TriggerMode_t.CAEN_DGTZ_TRGMODE_ACQ_ONLY, 0x00);
            ret |= CAENDigitizer.CAEN_DGTZ_SetSWTriggerMode(handle, CAEN_DGTZ_TriggerMode_t.CAEN_DGTZ_TRGMODE_ACQ_ONLY);
            ret |= (int)CAENDigitizer.CAEN_DGTZ_SetMaxNumAggregatesBLT(handle, MAX_AGGR_NUM_PER_BLOCK_TRANSFER);
            ret |= (int)CAENDigitizer.CAEN_DGTZ_SetAcquisitionMode(handle, CAEN_DGTZ_AcqMode_t.CAEN_DGTZ_SW_CONTROLLED);
            ret |= (int)CAENDigitizer.CAEN_DGTZ_SetDPPAcquisitionMode(handle, parameters.AcqMode, CAEN_DGTZ_DPP_SaveParam_t.CAEN_DGTZ_DPP_SAVE_PARAM_ChargeAndTime);

            // CTIN logic
            if (parameters.TrgMode == 2)
            {
                uint d32 = 0;
                parameters.DisSelfTrigger = 1;  // à copier aussi dans DPPParams si besoin
                ret |= CAENDigitizer.CAEN_DGTZ_ReadRegister(handle, 0x8000, out d32);
                d32 &= ~(0x3u << 20); // met les bits 20 et 21 à 0
                ret |= CAENDigitizer.CAEN_DGTZ_WriteRegister(handle, 0x8000, d32);
            }
            else
            {
                parameters.DisSelfTrigger = 0;
            }

            // PreTrigger
            ret |= CAENDigitizer.CAEN_DGTZ_SetDPPPreTriggerSize(handle, -1, parameters.PreTrigger);

            // Set DPP Parameters
            CAEN_DGTZ_DPP_QDC_Params_t dppParams = parameters.DPPParams;

            IntPtr dppParamsPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(CAEN_DGTZ_DPP_QDC_Params_t)));

            try
            {
                Marshal.StructureToPtr(dppParams, dppParamsPtr, false);

                ret |= (int)CAEN_DGTZ_SetDPPParameters(handle, groupMask, dppParamsPtr);
            }
            finally
            {
                Marshal.FreeHGlobal(dppParamsPtr);
            }

            // Set Record Length
            ret |= CAENDigitizer.CAEN_DGTZ_SetRecordLength(handle, parameters.RecordLength, -1);

            // Set DC Offsets
            for (uint i = 0; i < equippedGroups; i++)
            {
                ret |= CAENDigitizer.CAEN_DGTZ_SetGroupDCOffset(handle, i, parameters.DCoffset[i]);
                if (ret != (int)CAEN_DGTZ_ErrorCode.CAEN_DGTZ_Success)
                {
                    Debug.WriteLine($"Error setting DC offset for group {i}.");
                }
            }

            // Set number of events per buffer
            ret |= (int)CAENDigitizer.CAEN_DGTZ_SetDPPEventAggregation(handle, (int)parameters.NevAggr, 0);

            // Enable test pulse (optional)
#if ENABLE_TEST_PULSE
                {
                    uint d32 = 0;
                    ret |= CAENDigitizer.CAEN_DGTZ_ReadRegister(handle, 0x811C, ref d32);
                    ret |= CAENDigitizer.CAEN_DGTZ_WriteRegister(handle, 0x811C, d32 | (1u << 15));
                    ret |= CAENDigitizer.CAEN_DGTZ_WriteRegister(handle, 0x8168, 2);
                }
#endif

            // Set IO Level and sync mode
            ret |= (int)CAENDigitizer.CAEN_DGTZ_SetIOLevel(handle, CAEN_DGTZ_IOLevel_t.CAEN_DGTZ_IOLevel_NIM);
            ret |= (int)CAENDigitizer.CAEN_DGTZ_SetRunSynchronizationMode(handle, CAEN_DGTZ_RunSyncMode_t.CAEN_DGTZ_RUN_SYNC_Disabled);

            // Final error check
            if (ret != (int)CAEN_DGTZ_ErrorCode.CAEN_DGTZ_Success)
            {
                Debug.WriteLine("Errors during Digitizer Configuration.");
                return -1;
            }

            return 0;
        }
        private void PrintMenu()
        {
            Debug.WriteLine("\ns ) Start acquisition");
            Debug.WriteLine("S ) Stop acquisition");
            Debug.WriteLine("R ) Reload configuration file and restart");
            Debug.WriteLine("t ) Send a software trigger");
            Debug.WriteLine("T ) Enable/Disable continuous software trigger");
            Debug.WriteLine("c ) Change active channel");
            Debug.WriteLine("g ) Change active group index");
            Debug.WriteLine("0 ) Set Analog Waveform 1 = Input");
            Debug.WriteLine("1 ) Set Analog Waveform 1 = Smoothed Input");
            Debug.WriteLine("2 ) Set Analog Waveform 1 = Baseline");
            Debug.WriteLine("l ) Save Charge and Timetag to file");
            Debug.WriteLine("r ) Reset Histograms");
            Debug.WriteLine("q ) Quit\n");
            Debug.WriteLine("[SPACE] This help");
        }
        private int ResetStatistics()
        {
            gBytesRead = 0;
            gTotEvCnt = 0;
            gPrevTotEvCnt = 0;

            // Réinitialiser le tableau gChEvCnt
            Array.Clear(gChEvCnt, 0, gChEvCnt.Length);

            // Réinitialiser le tableau gPrevChEvCnt
            Array.Clear(gPrevChEvCnt, 0, gPrevChEvCnt.Length);

            // Remettre à zéro les histogrammes
            for (int i = 0; i < gEquippedChannels; ++i)
                Array.Clear(gHisto[i], 0, gHisto[i].Length);

            gLoops = 0;
            return 0;
        }
        private int RunAcquisition(StreamWriter csvFile)
        {
            int ret;
            uint bsize = (uint)(1024 * 1024); // Allocate  buffer size — change as needed

            uint[] NumEvents = new uint[MAX_CHANNELS];
            int eventSize = Marshal.SizeOf<CAEN_DGTZ_DPP_QDC_Event_t>();

            // Allocate acquisition buffer if not already done
            if (gAcqBuffer == IntPtr.Zero)
                gAcqBuffer = Marshal.AllocHGlobal((int)bsize); // You must free this somewhere else

            // Send SW trigger if requested
            if (gSWTrigger != 0)
            {
                if (gSWTrigger == 1)
                    gSWTrigger = 0;

                ret = CAEN_DGTZ_SendSWtrigger(gHandle);
                if (ret != (int)CAEN_DGTZ_ErrorCode.CAEN_DGTZ_Success)
                {
                    Debug.WriteLine($"Error sending software trigger (ret = {ret}): exiting...");
                }
            }

            //Array.Clear(NumEvents, 0, NumEvents.Length);


            // Read data
            ret = (int)CAEN_DGTZ_ReadData(gHandle, CAEN_DGTZ_ReadMode_t.CAEN_DGTZ_SLAVE_TERMINATED_READOUT_MBLT, gAcqBuffer, ref bsize);
            gLoops++;


            if (ret != (int)CAEN_DGTZ_ErrorCode.CAEN_DGTZ_Success)
            {
                Debug.WriteLine("Readout Error");
                digitizerConnectedStatus.IsOn = false;
                return ret;
            }
            if (bsize == 0)
                return 0;

            // Decode events
            ret = (int)CAEN_DGTZ_GetDPPEvents(gHandle, gAcqBuffer, bsize, gEvent, NumEvents);
            if (ret != (int)CAEN_DGTZ_ErrorCode.CAEN_DGTZ_Success)
            {
                Debug.WriteLine($"Error during CAEN_DGTZ_GetDPPEvents() call (ret = {ret}): exiting...");
            }

            gCurrTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            // Plot histogram
            if ((dpp_qdc.gCurrTime - dpp_qdc.gPrevHPlotTime) > 1000)
            {

                if (gParams.SaveBin != 0 && binaryOpen)
                {
                    if (!headerWritten)
                    {
                        binaryFile.Write((ushort)0xCAE1); // Write header once
                        headerWritten = true;
                    }
                }

                SpectralPlotPanel.Children.Clear();
                foreach (uint i in gActiveChannels)
                {
                    for (int j = 0; j < NumEvents[i]; ++j)
                    {
                        IntPtr eventPtr = IntPtr.Add(gEvent[i], j * eventSize);
                        var evt = Marshal.PtrToStructure<CAEN_DGTZ_DPP_QDC_Event_t>(eventPtr);

                        uint charge = (uint)(evt.Charge & 0xFFFF);
                        gTotEvCnt++;

                        // Update histogram
                        if (charge < HISTO_NBIN && charge >= CHARGE_LLD_CUT && charge <= CHARGE_ULD_CUT && evt.Overrange == 0)
                        {
                            gHisto[i][charge]++;
                        }

                        gCurrTimeTag[i] = evt.TimeTag;

                        /* Check roll over of time tag */
                        if (evt.TimeTag < gPrevTimeTag[i])
                            gETT[i]++;

                        gExtendedTimeTag[i] = ((ulong)gETT[i] << 32) + (ulong)evt.TimeTag;

                        if (gParams.SaveBin != 0 && binaryOpen)
                        {
                            binaryFile.Write((ushort)0);                 // Placeholder or event type?
                            binaryFile.Write((ushort)i);                 // Channel index
                            binaryFile.Write((ulong)gExtendedTimeTag[i]); // Extended timestamp
                            binaryFile.Write((ushort)evt.Charge); // Charge
                            binaryFile.Write((uint)0);                   // Padding or reserved
                        }

                    }

                    double[] energyX;
                    double[] countsY;

                    bool isCalibrated = calibrationData.ContainsKey(i);

                    if (isCalibrated)
                    {
                        var (a, b, c) = calibrationData[i];
                        energyX = Enumerable.Range(0, dpp_qdc.HISTO_NBIN)
                                            .Select(ch => a * ch * ch + b * ch + c)
                                            .ToArray();
                        countsY = dpp_qdc.gHisto[i].Select(x => (double)x).ToArray();
                    }
                    else
                    {
                        // Pas de calibration => X = canal brut (0 à 8191)
                        energyX = Enumerable.Range(0, dpp_qdc.HISTO_NBIN).Select(ch => (double)ch).ToArray();
                        countsY = dpp_qdc.gHisto[i].Select(x => (double)x).ToArray();
                    }

                    UpdateSpectralPlots(i, energyX, countsY, isCalibrated);
                    if (double.TryParse(minGating.Text, out double gateMin) &&
                        double.TryParse(maxGating.Text, out double gateMax) &&
                        double.TryParse(temporalBinning.Text, out double t_bin))
                    {
                        long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

                        // Init timestamp si nécessaire
                        if (!lastBinTimestamp.ContainsKey(i))
                            lastBinTimestamp[i] = now;

                        // Init des listes si nécessaire
                        if (!sumCountsDict.ContainsKey(i))
                            sumCountsDict[i] = new List<double>();
                        if (!timeBinsDict.ContainsKey(i))
                            timeBinsDict[i] = new List<double>();

                        // Init compteur d'itération
                        if (!binIteration.ContainsKey(i))
                            binIteration[i] = 0;

                        // Init somme précédente
                        if (!previousSum.ContainsKey(i))
                            previousSum[i] = 0;

                        if (now - lastBinTimestamp[i] >= t_bin * 1000)
                        {
                            // === Intégrale dans la fenêtre de gating ===
                            double currentSum = 0;
                            for (int k = 0; k < energyX.Length; k++)
                            {
                                if (energyX[k] >= gateMin && energyX[k] <= gateMax)
                                    currentSum += countsY[k];
                            }

                            // === Calcule de la différence d’intégrale ===
                            double deltaSum = currentSum - previousSum[i];
                            previousSum[i] = currentSum;

                            double time = binIteration[i] * t_bin;
                            binIteration[i]++;

                            sumCountsDict[i].Add(deltaSum);
                            timeBinsDict[i].Add(time);

                            UpdateBinningPlots(i, sumCountsDict[i], timeBinsDict[i]);

                            lastBinTimestamp[i] = now;

                            if (channelLongitudinal.SelectedItem is string ch1Str &&
                                channelTransverse.SelectedItem is string ch2Str &&
                                uint.TryParse(ch1Str.Replace("CH", ""), out uint ch1) &&
                                uint.TryParse(ch2Str.Replace("CH", ""), out uint ch2))
                            {
                                var alpha = new List<double>();
                                int count = Math.Min(sumCountsDict[ch1].Count, sumCountsDict[ch2].Count);

                                for (int k = 0; k < count; k++)
                                {

                                    if (sumCountsDict[ch1][k] + sumCountsDict[ch2][k] != 0)
                                        alpha.Add((sumCountsDict[ch1][k] - sumCountsDict[ch2][k]) / (sumCountsDict[ch1][k] + sumCountsDict[ch2][k]));
                                    else
                                        alpha.Add(double.NaN);
                                }

                                UpdateAsymmetryPlots(alpha, timeBinsDict[i]);
                            }
                        }
                    }
                }
                gPrevHPlotTime = gCurrTime;
                gBytesRead += bsize;
            }
            return 0;
        }
        private void UpdateSpectralPlots(uint i, double[] energyX, double[] countsY, bool isCalibrated)
        {
            Dispatcher.Invoke(() =>
            {
                var plotHeight = (this.Height - 100) / gActiveChannels.Count; // -100 offset for the start measurment bar
                if (plotHeight < 200)
                {
                    plotHeight = 200;
                }
                var plotControl = new WpfPlot
                {
                    Height = plotHeight,
                };

                var plt = plotControl.Plot;
                plotControl.Name = "CH" + i.ToString();

                var barPlot = plt.Add.Bars(energyX, countsY);


                foreach (var bar in barPlot.Bars)
                {
                    bar.LineWidth = 1;
                    bar.LineColor = new ScottPlot.Color(blue.R, blue.G, blue.B);
                }

                // === THEME SOMBRE ===
                ScottPlot.TickGenerators.NumericAutomatic myTickGenerator = new ScottPlot.TickGenerators.NumericAutomatic();
                myTickGenerator.LabelFormatter = CustomFormatter;
                plt.Axes.Left.TickGenerator = myTickGenerator;
                plt.Axes.AutoScale();
                var limits = plt.Axes.GetLimits();
                plt.Axes.SetLimits(0, limits.Right, 0, limits.Top);
                plt.FigureBackground.Color = new ScottPlot.Color(darkBackground.R, darkBackground.G, darkBackground.B);
                plt.Axes.Color(new ScottPlot.Color(textColor.R, textColor.G, textColor.B));

                plt.Grid.XAxisStyle.MajorLineStyle.IsVisible = false;
                plt.Grid.XAxisStyle.MinorLineStyle.IsVisible = false;
                plt.Grid.YAxisStyle.MajorLineStyle.IsVisible = false;
                plt.Grid.YAxisStyle.MinorLineStyle.IsVisible = false;
                // =====================

                plt.XLabel(isCalibrated ? "Energy (keV)" : "ADC channels");
                plt.YLabel("Count");

                plt.Title(isCalibrated ? $"Channel {i} (Calibrated)" : $"Channel {i} (ADC counts)");

                if (double.TryParse(minGating.Text, out double gateMin) &&
                    double.TryParse(maxGating.Text, out double gateMax))
                {
                    var gateSpan = plt.Add.HorizontalSpan(gateMin, gateMax, color: new ScottPlot.Color(green.R, green.G, green.B, 50));

                    var lineMin = plt.Add.VerticalLine(gateMin, color: new ScottPlot.Color(green.R, green.G, green.B), pattern: LinePattern.Dashed);
                    lineMin.Text = "Min";
                    lineMin.LabelOppositeAxis = true;

                    var lineMax = plt.Add.VerticalLine(gateMax, color: new ScottPlot.Color(green.R, green.G, green.B), pattern: LinePattern.Dashed);
                    lineMax.Text = "Max";
                    lineMax.LabelOppositeAxis = true;
                }

                SpectralPlotPanel.Children.Add(plotControl);
                SortPlotsByTitle();

                plotControl.Refresh();
            });
        }
        private static string CustomFormatter(double arg)
        {
            if (arg == Math.Floor(arg)) // whole number 
            {
                return arg.ToString();
            }
            else
                return "";
        }
        private void SortPlotsByTitle()
        {
            // Get all WpfPlot items from the StackPanel
            var plots = SpectralPlotPanel.Children.OfType<WpfPlot>().ToList();

            // Parse the numeric suffix from each plot's title
            var sorted = plots.OrderBy(p =>
            {
                string title = p.Name;
                string numberPart = new string(title.Where(char.IsDigit).ToArray());
                return int.TryParse(numberPart, out int number) ? number : int.MaxValue;
            }).ToList();

            // Clear and re-add in sorted order
            SpectralPlotPanel.Children.Clear();
            foreach (var plot in sorted)
                SpectralPlotPanel.Children.Add(plot);
        }
        private void UpdateBinningPlots(uint i, List<double> sumCounts, List<double> timeBins)
        {
            Dispatcher.Invoke(() =>
            {
                string plotName = "BIN_CH" + i.ToString();

                // Chercher si un plot avec ce nom existe déjà
                var existingPlot = BinningPlotPanel.Children
                    .OfType<WpfPlot>()
                    .FirstOrDefault(p => p.Name == plotName);

                if (existingPlot != null)
                {
                    // Mettre à jour les données du scatter existant
                    var plt = existingPlot.Plot;
                    plt.Clear(); // Supprime les anciennes courbes

                    var scatterPlot = plt.Add.Scatter(
                        timeBins.ToArray(), sumCounts.ToArray(),
                        color: new ScottPlot.Color(green.R, green.G, green.B));
                    scatterPlot.LineWidth = 2;

                    plt.Axes.AutoScale();
                    existingPlot.Refresh();
                }
                else
                {
                    // === Création d’un nouveau plot ===
                    var plotHeight = (this.Height - 90) / gActiveChannels.Count;
                    if (plotHeight < 200)
                        plotHeight = 200;

                    var plotControl = new WpfPlot
                    {
                        Height = plotHeight,
                        Name = plotName
                    };

                    var plt = plotControl.Plot;

                    var scatterPlot = plt.Add.Scatter(
                        timeBins.ToArray(), sumCounts.ToArray(),
                        color: new ScottPlot.Color(blue.R, blue.G, blue.B));
                    scatterPlot.LineWidth = 2;

                    // THEME SOMBRE
                    ScottPlot.TickGenerators.NumericAutomatic myTickGenerator = new ScottPlot.TickGenerators.NumericAutomatic();
                    myTickGenerator.LabelFormatter = CustomFormatter;
                    plt.Axes.Left.TickGenerator = myTickGenerator;
                    plt.Axes.AutoScale();
                    var limits = plt.Axes.GetLimits();
                    plt.Axes.SetLimits(0, limits.Right, 0, limits.Top);
                    plt.FigureBackground.Color = new ScottPlot.Color(darkBackground.R, darkBackground.G, darkBackground.B);
                    plt.Axes.Color(new ScottPlot.Color(textColor.R, textColor.G, textColor.B));

                    plt.Grid.XAxisStyle.MajorLineStyle.IsVisible = false;
                    plt.Grid.XAxisStyle.MinorLineStyle.IsVisible = false;
                    plt.Grid.YAxisStyle.MajorLineStyle.IsVisible = false;
                    plt.Grid.YAxisStyle.MinorLineStyle.IsVisible = false;

                    plt.XLabel("Time (s)");
                    plt.YLabel("Gated Integral");
                    plt.Title($"Channel {i}");

                    BinningPlotPanel.Children.Add(plotControl);
                    plotControl.Refresh();
                }
            });
        }
        private void UpdateAsymmetryPlots(List<double> alphaValues, List<double> timeBins)
        {
            Dispatcher.Invoke(() =>
            {
                string plotName = "ASYMMETRY_PLOT";

                var existingPlot = AsymmetryPlotPanel.Children
                    .OfType<WpfPlot>()
                    .FirstOrDefault(p => p.Name == plotName);

                if (existingPlot != null)
                {
                    var plt = existingPlot.Plot;
                    plt.Clear();

                    var scatterPlot = plt.Add.Scatter(
                        timeBins.ToArray(), alphaValues.ToArray(),
                        color: new ScottPlot.Color(yellow.R, yellow.G, yellow.B));
                    scatterPlot.LineWidth = 2;

                    plt.Axes.AutoScale();
                    existingPlot.Refresh();
                }
                else
                {
                    var plotControl = new WpfPlot
                    {
                        Height = this.Height - 90,
                        Name = plotName
                    };

                    var plt = plotControl.Plot;

                    var scatterPlot = plt.Add.Scatter(
                        timeBins.ToArray(), alphaValues.ToArray(),
                        color: new ScottPlot.Color(255, 200, 0));
                    scatterPlot.LineWidth = 2;

                    // Thème sombre
                    ScottPlot.TickGenerators.NumericAutomatic myTickGenerator = new ScottPlot.TickGenerators.NumericAutomatic();
                    myTickGenerator.LabelFormatter = CustomFormatter;
                    plt.Axes.Left.TickGenerator = myTickGenerator;
                    plt.Axes.AutoScale();
                    var limits = plt.Axes.GetLimits();
                    plt.Axes.SetLimits(0, limits.Right, -1.1, 1.1); // Alpha ∈ [-1, 1]
                    plt.FigureBackground.Color = new ScottPlot.Color(darkBackground.R, darkBackground.G, darkBackground.B);
                    plt.Axes.Color(new ScottPlot.Color(textColor.R, textColor.G, textColor.B));

                    plt.Grid.XAxisStyle.MajorLineStyle.IsVisible = false;
                    plt.Grid.XAxisStyle.MinorLineStyle.IsVisible = false;
                    plt.Grid.YAxisStyle.MajorLineStyle.IsVisible = false;
                    plt.Grid.YAxisStyle.MinorLineStyle.IsVisible = false;

                    plt.XLabel("Time (s)");
                    plt.YLabel("Asymmetry");
                    plt.Title("Asymmetry");

                    AsymmetryPlotPanel.Children.Add(plotControl);
                    plotControl.Refresh();
                }
            });
        }
        private void PrintStatistics(uint refresh_time)
        {
            long elapsed;
            ulong PrevEvCnt = 0;

            gCurrTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            elapsed = gCurrTime - gPrevTime;
            gRunElapsedTime = gCurrTime - gRunStartTime;

            if (elapsed > refresh_time)
            {
                ulong diff;
                gTotEvCnt = 0;

                for (int i = 0; i < gEquippedChannels; ++i)
                {
                    gTotEvCnt += gChEvCnt[i];
                }
                /*
                Debug.WriteLine("*********** Global statistics ***************");
                Debug.WriteLine("=============================================\n");
                Debug.WriteLine($"Run ID               = {gRunID}");
                Debug.WriteLine($"Elapsed time         = {gRunElapsedTime / 1000} s");
                Debug.WriteLine($"Readout Loops        = {gLoops}");
                Debug.WriteLine($"Events               = {gTotEvCnt}");
                Debug.WriteLine($"Readout Rate         = {(float)gBytesRead / 1024 / elapsed:F2} MB/s\n");

                Debug.WriteLine($"******** Group  {grp4stats} statistics **************\n");
                Debug.WriteLine("Ch  Rate(KHz)   EvCounts\n");
                */
                for (int i = 0; i < 8; ++i)
                {
                    int chIndex = grp4stats * 8 + i;
                    diff = gChEvCnt[chIndex] - gPrevChEvCnt[chIndex];
                    if (gChEvCnt[chIndex] > 0)
                    {
                        Debug.WriteLine($"{chIndex,2} {((double)diff / elapsed):10.3f} {gChEvCnt[chIndex],10}");
                    }
                    else
                    {
                        Debug.WriteLine($"{chIndex,2}   -");
                    }
                    gPrevChEvCnt[chIndex] = gChEvCnt[chIndex];
                }
                gBytesRead = 0;
                gPrevTime = gCurrTime;
                PrevEvCnt = gTotEvCnt;
            }
        }
        public void StartGammaMeasurement() // Start the measurmenent
        {

            headerWritten = false;
            binaryOpen = false; 
            if (gAcqrun == 0)
            {
                gCurrTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                CAEN_DGTZ_SWStartAcquisition(gHandle);
                gAcqrun = 1;
                acqTimer.Start();
                mainWindow.GeneralClockTimer.Start();
            }
            if(mainWindow.dataLogger.isFolderChosen == true)
            {
                string runFolder = mainWindow.dataLogger.runDirectory;
                string spectroFolder = System.IO.Path.Combine(runFolder, "spectrocopy");
                if (!Directory.Exists(spectroFolder))
                    Directory.CreateDirectory(spectroFolder);

                // Nom du fichier (ex: run_2025-07-24_14-32-00.BIN)
                string runName = System.IO.Path.GetFileName(runFolder); // ex: run_2025-07-24_14-32-00
                string fname = $"{runName}.BIN";

                // Chemin complet du fichier
                string filename = System.IO.Path.Combine(spectroFolder, fname);

                // Crée le fichier binaire
                binaryFile = new BinaryWriter(File.Open(filename, FileMode.Create));

                // Affiche dans l’interface
                filenameTextBlock.Text = $" FILE NAME :  {runName}";

                // Debug
                System.Diagnostics.Debug.WriteLine($"Opened binary file: {filename}");
                binaryOpen = true;
            }
        }
        public void StopGammaMeasurement() // Stop the measurement
        {
            gAcqrun = 0;
            gStopped = 1;
            gRestart = 1;
            if (binaryFile != null && binaryOpen)
            {
                binaryFile.Close();
                binaryFile = null;

                filenameTextBlock.Text = "FILE NAME : ";

                binaryOpen = false;
            }


        }
        private void OpenChannelSelectionWindow(object sender, RoutedEventArgs e)
        {
            var selectionWindow = new ChannelSelectionWindow();
            bool? result = selectionWindow.ShowDialog();
            if (result == true)
            {
                selectedChannels = selectionWindow.ChannelStates;

                gActiveChannels.Clear();

                foreach (var kvp in selectedChannels)
                {
                    if (kvp.Value)
                    {
                        gActiveChannels.Add((uint)kvp.Key);
                    }
                }

                ChannelButtonPanel.Children.Clear();

                foreach (var kvp in selectedChannels)
                {
                    int ch = kvp.Key;
                    bool isSelected = kvp.Value;

                    if (isSelected)
                    {
                        Button btn = new Button
                        {
                            Content = $"CH{ch}",
                            Height = 30,
                            Width = 90,
                            Margin = new Thickness(2),
                            IsEnabled = false, // bouton désactivé
                            Background = (Brush)this.Resources["myDarkBlue"],
                            Foreground = Brushes.White
                        };

                        ChannelButtonPanel.Children.Add(btn);
                    }
                }
                UpdateChannelComboBoxes();
            }
        }
        private void UpdateChannelComboBoxes()
        {
            var selectedChannelNames = selectedChannels
                .Where(kvp => kvp.Value)
                .Select(kvp => $"CH{kvp.Key}")
                .ToList();

            channelLongitudinal.ItemsSource = selectedChannelNames;
            channelTransverse.ItemsSource = selectedChannelNames;

            // Optionnel : Sélectionne le premier élément si aucun n'est sélectionné
            if (channelLongitudinal.SelectedItem == null && selectedChannelNames.Count > 0)
                channelLongitudinal.SelectedIndex = 0;

            if (channelTransverse.SelectedItem == null && selectedChannelNames.Count > 0)
                channelTransverse.SelectedIndex = 0;
        }
        private void OpenCalibrationWindow(object sender, RoutedEventArgs e)
        {
            var selectedChannelIds = selectedChannels
                .Where(kvp => kvp.Value)
                .Select(kvp => (uint)kvp.Key)
                .ToList();

            if (!selectedChannelIds.Any())
            {
                MessageBox.Show("No channels selected for calibration.");
                return;
            }

            var calibrationWindow = new CalibrationWindow(selectedChannelIds);
            bool? result = calibrationWindow.ShowDialog();

            if (result == true)
            {
                calibrationData = calibrationWindow.CalibrationResults;

                foreach (var entry in calibrationData)
                {
                    uint channel = entry.Key;
                    double a = entry.Value.a;
                    double b = entry.Value.b;
                    double c = entry.Value.c;
                }
            }
        }
        private void ConnectDigitizerClick(object sender, RoutedEventArgs e)
        {
            int ret;
            // Set Parameters (default values or read from config file)
            ret = SetupParameters(ref gParams, configFile);
            if (ret < 0)
            {
                Debug.WriteLine("Error in setting parameters");
                Debug.WriteLine("Exiting...");
                return; // Exit if parameters setup fails
            }
            ret = SetupAcquisition();
            if (ret != 0)
            {
                Debug.WriteLine("Error during acquisition setup (ret = %d) .... Exiting\n", ret);
                digitizerConnectedStatus.IsOn = false;
                running = 0;
            }
            else
            {
                digitizerConnectedStatus.IsOn = true;
            }
        }
        private void OpenConfigFileClick(object sender, RoutedEventArgs e)
        {
            string filePath = configFile;

            if (File.Exists(filePath))
            {
                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true // Ouvre avec l'application par défaut
                };
                System.Diagnostics.Process.Start(psi);
            }
            else
            {
                MessageBox.Show("Le fichier texte n'existe pas.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        private void UpdateParametersClick(object sender, RoutedEventArgs e)
        {
            int ret;
            // Set Parameters (default values or read from config file)
            ret = SetupParameters(ref gParams, configFile);
            if (ret < 0)
            {
                Debug.WriteLine("Error in setting parameters");
                Debug.WriteLine("Exiting...");
                return; // Exit if parameters setup fails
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
    }
}
