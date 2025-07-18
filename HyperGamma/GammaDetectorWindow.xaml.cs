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
using System.Collections;
using ScottPlot.Plottables;
using ScottPlot.WPF;
using System.Reflection.Emit;


namespace HyperGamma
{
    /// <summary>
    /// Interaction logic for GammaDetectorWindow.xaml
    /// </summary>
    public partial class GammaDetectorWindow : Window
    {
        public ChartValues<ObservableValue> HistogramValues { get; set; }
        public List<string> HistogramLabels { get; set; }

        string home_directory = @"C:\Users\Gamma_MRI";
        string configFile = "C:\\Users\\Gamma_MRI\\CAENDPP-QDC_Demo\\config.txt";
        string plotdata_file = "C:\\Users\\Gamma_MRI\\CAENDPP-QDC_Demo\\PlotData.txt";
        string plotwave_file = "C:\\Users\\Gamma_MRI\\CAENDPP-QDC_Demo\\PlotWave.txt";

        private static uint EventID = 0;

        private DispatcherTimer acqTimer;
        private StreamWriter csvFile;

        private List<ScottPlot.Plottables.BarPlot> barPlots;

        private bool isCH1On = false;
        private bool isCH2On = false;
        private bool isCH3On = false;
        private bool isCH4On = false;
        private bool isCH5On = false;
        private bool isCH6On = false;
        private bool isCH7On = false;
        private bool isCH8On = false;


        public GammaDetectorWindow()
        {
            InitializeComponent();

            //HistogramValues = new ChartValues<ObservableValue>(Enumerable.Range(0, 8192).Select(_ => new ObservableValue(0)));
            //HistogramLabels = new List<string>();
            DataContext = this;

            var values = new ObservableValue[1500];
            for (int i = 0; i < values.Length; i++)
                values[i] = new ObservableValue(0);
            HistogramValues = new ChartValues<ObservableValue>(values);

            // Explicitly initialize DPPParams if not using the constructor approach
            gParams.DPPParams = new CAEN_DGTZ_DPP_QDC_Params_t(); // Initialize DPPParams
            gParams.DCoffset = new uint[MAX_CHANNELS]; // Initialize DCoffset array
            // Explicitly initialize DefaultTriggerThr (if needed)
            gParams.DefaultTriggerThr = new uint(); // Assign a default value for DefaultTriggerThr
            gParams.TriggerThreshold = new uint[MAX_CHANNELS];

            /*
        // give the plot a dark background with light text
            MyScottPlot.Plot.FigureBackground.Color = new ScottPlot.Color("#1c1c1e");
            MyScottPlot.Plot.Axes.Color(new ScottPlot.Color("#888888"));

            // shade regions between major grid lines
            MyScottPlot.Plot.Grid.XAxisStyle.FillColor1 = new ScottPlot.Color("#888888").WithAlpha(10);
            MyScottPlot.Plot.Grid.YAxisStyle.FillColor1 = new ScottPlot.Color("#888888").WithAlpha(10);

            // set grid line colors
            MyScottPlot.Plot.Grid.XAxisStyle.MajorLineStyle.Color = ScottPlot.Colors.White.WithAlpha(15);
            MyScottPlot.Plot.Grid.YAxisStyle.MajorLineStyle.Color = ScottPlot.Colors.White.WithAlpha(15);
            MyScottPlot.Plot.Grid.XAxisStyle.MinorLineStyle.Color = ScottPlot.Colors.White.WithAlpha(5);
            MyScottPlot.Plot.Grid.YAxisStyle.MinorLineStyle.Color = ScottPlot.Colors.White.WithAlpha(5);

            // enable minor grid lines by defining a positive width
            MyScottPlot.Plot.Grid.XAxisStyle.MinorLineStyle.Width = 1;
            MyScottPlot.Plot.Grid.YAxisStyle.MinorLineStyle.Width = 1;
            MyScottPlot.Refresh();

            */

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
                running = 0;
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
            parameters.SaveList = 0;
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
                        else if (key == "SaveList")
                            parameters.SaveList = uint.Parse(tokens[1]);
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
                    Environment.Exit(-1);
                }
            }

            //Array.Clear(NumEvents, 0, NumEvents.Length);


            // Read data
            ret = (int)CAEN_DGTZ_ReadData(gHandle, CAEN_DGTZ_ReadMode_t.CAEN_DGTZ_SLAVE_TERMINATED_READOUT_MBLT, gAcqBuffer, ref bsize);
            gLoops++;


            if (ret != (int)CAEN_DGTZ_ErrorCode.CAEN_DGTZ_Success)
            {
                Debug.WriteLine("Readout Error");
                return ret;
            }
            if (bsize == 0)
                return 0;

            // Decode events
            ret = (int)CAEN_DGTZ_GetDPPEvents(gHandle, gAcqBuffer, bsize, gEvent, NumEvents);
            if (ret != (int)CAEN_DGTZ_ErrorCode.CAEN_DGTZ_Success)
            {
                Debug.WriteLine($"Error during CAEN_DGTZ_GetDPPEvents() call (ret = {ret}): exiting...");
                Environment.Exit(-1);
            }

            // Save CSV
            if (gSaveCSVFile != 0)
            {
                for (int j = 0; j < NumEvents[0]; ++j)
                {
                    IntPtr firstEventPtr = IntPtr.Add(gEvent[0], j * eventSize);
                    var firstEvt = Marshal.PtrToStructure<CAEN_DGTZ_DPP_QDC_Event_t>(firstEventPtr);

                    ulong timestamp = firstEvt.TimeTag;
                    csvFile.Write($"{timestamp}");
                    csvFile.Write($",{EventID}");
                    EventID++;
                    for (int i = 0; i < gEquippedChannels; ++i)
                    {
                        IntPtr evtPtr = IntPtr.Add(gEvent[i], j * eventSize);
                        var evt = Marshal.PtrToStructure<CAEN_DGTZ_DPP_QDC_Event_t>(evtPtr);
                        if (((gParams.ChannelTriggerMask >> i) & 0x1) != 0)
                        {
                            csvFile.Write($",{evt.Charge}");
                        }
                        else
                        {
                            csvFile.Write($",0");
                        }
                    }
                    csvFile.WriteLine();
                }
            }

            gCurrTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            // Plot histogram
            if ((dpp_qdc.gCurrTime - dpp_qdc.gPrevHPlotTime) > 1000)
            {
                PlotStack.Children.Clear();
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



                    }
                      
                    
                    // Mettre à jour les valeurs en place sans recréer l'objet
                    Dispatcher.Invoke(() =>
                    {
                        //for (int k = 0; k < histo.Length && k < HistogramValues.Count && k < 1500; k++)
                        //{
                        //    HistogramValues[k] = new ObservableValue(histo[k]);
                        //}


                        double[] doubleArray = dpp_qdc.gHisto[i].Select(x => (double)x).ToArray(); 

                        var plotControl = new WpfPlot
                        {
                            Height = 150,
                            Margin = new Thickness(0, 5, 0, 5)
                        };

                        var plt = plotControl.Plot;

                        var bar = plt.Add.Bars(doubleArray);

                        plt.Title($"Plot {PlotStack.Children.Count + 1}");

                        PlotStack.Children.Add(plotControl);
                        plotControl.Refresh();
                    });
                }
                gPrevHPlotTime = gCurrTime;
                gBytesRead += bsize;
            }

            
            return 0;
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

                Debug.WriteLine("*********** Global statistics ***************");
                Debug.WriteLine("=============================================\n");
                Debug.WriteLine($"Run ID               = {gRunID}");
                Debug.WriteLine($"Elapsed time         = {gRunElapsedTime / 1000} s");
                Debug.WriteLine($"Readout Loops        = {gLoops}");
                Debug.WriteLine($"Events               = {gTotEvCnt}");
                Debug.WriteLine($"Readout Rate         = {(float)gBytesRead / 1024 / elapsed:F2} MB/s\n");

                Debug.WriteLine($"******** Group  {grp4stats} statistics **************\n");
                Debug.WriteLine("Ch  Rate(KHz)   EvCounts\n");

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
        private void StartGammaButton_Click(object sender, RoutedEventArgs e) // Start the measurmenent
        {
            if (gAcqrun == 0)
            {
                gCurrTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                CAEN_DGTZ_SWStartAcquisition(gHandle);
                gAcqrun = 1;
                acqTimer.Start();
            }
        }
        private void StopGammaButton_Click(object sender, RoutedEventArgs e) // Stop the measurement
        {
            gAcqrun = 0;
            gStopped = 1;
            gRestart = 1;
        }

        private void GammaCH1Button_Click(object sender, RoutedEventArgs e)
        {
            if (!isCH1On)
            {
                isCH1On = true;
                GammaCH1Button.Background = (Brush)this.Resources["myDarkBlue"];
                if (!gActiveChannels.Contains(0))
                    gActiveChannels.Add(0);
            }
            else
            {
                isCH1On = false;
                GammaCH1Button.Background = (Brush)this.Resources["GreyBackground"];
                if (gActiveChannels.Contains(0))
                    gActiveChannels.Remove(0);
            }
        }

        private void GammaCH2Button_Click(object sender, RoutedEventArgs e)
        {
            if (!isCH2On)
            {
                isCH2On = true;
                GammaCH2Button.Background = (Brush)this.Resources["myDarkBlue"];
                if (!gActiveChannels.Contains(1))
                    gActiveChannels.Add(1);
            }
            else
            {
                isCH2On = false;
                GammaCH2Button.Background = (Brush)this.Resources["GreyBackground"];
                if (gActiveChannels.Contains(1))
                    gActiveChannels.Remove(1);
            }
        }

        private void GammaCH3Button_Click(object sender, RoutedEventArgs e)
        {
            if (!isCH3On)
            {
                isCH3On = true;
                GammaCH3Button.Background = (Brush)this.Resources["myDarkBlue"];
                if (!gActiveChannels.Contains(2))
                    gActiveChannels.Add(2);
            }
            else
            {
                isCH3On = false;
                GammaCH3Button.Background = (Brush)this.Resources["GreyBackground"];
                if (gActiveChannels.Contains(2))
                    gActiveChannels.Remove(2);
            }
        }
        private void GammaCH4Button_Click(object sender, RoutedEventArgs e)
        {
            if (!isCH4On)
            {
                isCH4On = true;
                GammaCH4Button.Background = (Brush)this.Resources["myDarkBlue"];
                if (!gActiveChannels.Contains(3))
                    gActiveChannels.Add(3);
            }
            else
            {
                isCH4On = false;
                GammaCH4Button.Background = (Brush)this.Resources["GreyBackground"];
                gActiveChannels.Remove(3);
            }
        }

        private void GammaCH5Button_Click(object sender, RoutedEventArgs e)
        {
            if (!isCH5On)
            {
                isCH5On = true;
                GammaCH5Button.Background = (Brush)this.Resources["myDarkBlue"];
                if (!gActiveChannels.Contains(4))
                    gActiveChannels.Add(4);
            }
            else
            {
                isCH5On = false;
                GammaCH5Button.Background = (Brush)this.Resources["GreyBackground"];
                gActiveChannels.Remove(4);
            }
        }

        private void GammaCH6Button_Click(object sender, RoutedEventArgs e)
        {
            if (!isCH6On)
            {
                isCH6On = true;
                GammaCH6Button.Background = (Brush)this.Resources["myDarkBlue"];
                if (!gActiveChannels.Contains(5))
                    gActiveChannels.Add(5);
            }
            else
            {
                isCH6On = false;
                GammaCH6Button.Background = (Brush)this.Resources["GreyBackground"];
                gActiveChannels.Remove(5);
            }
        }
        private void GammaCH7Button_Click(object sender, RoutedEventArgs e)
        {
            if (!isCH7On)
            {
                isCH7On = true;
                GammaCH7Button.Background = (Brush)this.Resources["myDarkBlue"];
                if (!gActiveChannels.Contains(6))
                    gActiveChannels.Add(6);
            }
            else
            {
                isCH7On = false;
                GammaCH7Button.Background = (Brush)this.Resources["GreyBackground"];
                gActiveChannels.Remove(6);
            }
        }

        private void GammaCH8Button_Click(object sender, RoutedEventArgs e)
        {
            if (!isCH8On)
            {
                isCH8On = true;
                GammaCH8Button.Background = (Brush)this.Resources["myDarkBlue"];
                if (!gActiveChannels.Contains(7))
                    gActiveChannels.Add(7);
            }
            else
            {
                isCH8On = false;
                GammaCH8Button.Background = (Brush)this.Resources["GreyBackground"];
                gActiveChannels.Remove(7);
            }
        }
    }
}
