using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static HyperGamma.Classes.CAENDigitizerType;

namespace HyperGamma.Classes
{
    internal class dpp_qdc
    {
        public const int MAX_CHANNELS = 64;
        public const int MAX_GROUPS = 8;

        public const int CONNECTION_TYPE_USB = 0;
        public const int CONNECTION_TYPE_OPT = 1;
        public const int CONNECTION_TYPE_AUTO = 255;

        public const int HISTO_NBIN = 8192;

        public const int MAX_AGGR_NUM_PER_BLOCK_TRANSFER = 1023;

        public const int ENABLE_TEST_PULSE = 1;

        public const string WORKING_DIR = "CAENDPP-QDC_Demo";
        public const string CONFIG_FILE_NAME = "config.txt";
        public const string PLOT_FILE = "PlotData.txt";
        public const string PLOT_WAVE = "PlotWave.txt";

        public const int REFRESH_RATE = 1000; // ms

        public const int CHARGE_LLD_CUT = 0;
        public const int CHARGE_ULD_CUT = (HISTO_NBIN - 1);

        [StructLayout(LayoutKind.Sequential)]
        public struct BoardParameters
        {
            public uint ConnectionType;
            public uint ConnectionLinkNum;
            public uint ConnectionConetNode;
            public uint ConnectionVMEBaseAddress;
            public uint RecordLength;
            public uint PreTrigger;
            public uint ActiveChannel;
            public uint PreGate;
            public uint ChargeSensitivity;
            public uint FixedBaseline;
            public uint BaselineMode;
            public uint TrgMode;
            public uint TrgSmoothing;
            public uint TrgHoldOff;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
            public uint[] TriggerThreshold;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public uint[] DCoffset;

            public uint NevAggr;
            public uint PulsePol;
            public uint EnChargePed;
            public uint SaveList;
            public uint SaveCSVFile;
            public uint DisTrigHist;
            public uint DisSelfTrigger;
            public uint EnTestPulses;
            public uint TestPulsesRate;
            public uint DefaultTriggerThr;
            public ulong ChannelTriggerMask;

            public CAEN_DGTZ_DPP_AcqMode_t AcqMode;
            public CAEN_DGTZ_DPP_QDC_Params_t DPPParams;
        }

        /* Data structures */

        public static int gHandle;

        /* Channel and group information */
        public static List<uint> gActiveChannels = new List<uint>();
        public static uint gEquippedChannels;
        public static uint gEquippedGroups;

        /* Histograms */
        public static uint[][] gHisto = new uint[MAX_CHANNELS][];

        /* Time Tags */
        public static ulong[] gExtendedTimeTag = new ulong[MAX_CHANNELS];
        public static ulong[] gETT = new ulong[MAX_CHANNELS];
        public static ulong[] gCurrTimeTag = new ulong[MAX_CHANNELS];
        public static ulong[] gPrevTimeTag = new ulong[MAX_CHANNELS];

        /* Board parameters */
        public static BoardParameters gParams;
        public static IntPtr DPPParams; // Equivalent à CAEN_DGTZ_DPP_QDC_Params_t*

        /* File paths */
        public static string home_directory = string.Empty;
        public static string w_dir;
        public static string config_file;
        public static string plotdata_file;
        public static string plotwave_file;

        /* List output files */
        public static StreamWriter[] gListFiles = new StreamWriter[MAX_CHANNELS];

        /* Board info */
        public static CAEN_DGTZ_BoardInfo_t gBoardInfo = new CAEN_DGTZ_BoardInfo_t
        {
            MezzanineSerNum = new byte[32], // 4 * 8
        };

        /* Events and waveforms */
        public static IntPtr[] gEvent = new IntPtr[MAX_CHANNELS]; // Pointeur vers CAEN_DGTZ_DPP_QDC_Event_t
        public static IntPtr gWaveforms; // Pointeur vers CAEN_DGTZ_DPP_QDC_Waveforms_t

        /* Acquisition state flags */
        public static int gSWTrigger;
        public static int running;
        public static int gAcqrun;
        public static int grp4stats;
        public static int gLoops;
        public static int gToggleTrace;
        public static int gSaveCSVFile;
        public static int gAnalogTrace;
        public static int gRestart;
        public static int gStopped;

        /* Buffers */
        public static IntPtr gAcqBuffer;
        public static IntPtr gEventPtr;

        /* Files for plotting */
        public static StreamWriter gHistPlotFile;
        public static StreamWriter gWavePlotFile;

        public static int gAcquisitionBufferAllocated;

        /* Runtime statistics */
        public static uint gBytesRead;
        public static ulong gTotEvCnt;
        public static ulong gPrevTotEvCnt;
        public static ulong[] gChEvCnt = new ulong[MAX_CHANNELS];
        public static ulong[] gPrevChEvCnt = new ulong[MAX_CHANNELS];

        /* Timing */
        public static long gCurrTime;
        public static long gPrevTime;
        public static long gPrevWPlotTime;
        public static long gPrevHPlotTime;
        public static long gPrevKeyTime;
        public static long gRunStartTime;
        public static long gRunElapsedTime;
        public static long gUpdateElapsedTime;

        public static string gRunID;


        /* *************************************************************************************************
        ** Function prototypes 
        ****************************************************************************************************/
        [DllImport("YourLibrary.dll")]
        public static extern int setup_acquisition();

        [DllImport("YourLibrary.dll")]
        public static extern int cleanup_on_exit(IntPtr csvFile); // FILE* → IntPtr

        [DllImport("YourLibrary.dll")]
        public static extern int ResetStatistics();

        [DllImport("YourLibrary.dll")]
        public static extern void PrintMenu();


        // Board parameters utility functions
        [DllImport("YourLibrary.dll")]
        public static extern void set_default_parameters(ref dpp_qdc.BoardParameters parameters);

        [DllImport("YourLibrary.dll", CharSet = CharSet.Ansi)]
        public static extern int load_configuration_from_file(string fname, ref dpp_qdc.BoardParameters parameters);

        [DllImport("YourLibrary.dll", CharSet = CharSet.Ansi)]
        public static extern int setup_parameters(ref dpp_qdc.BoardParameters parameters, string fname);

        [DllImport("YourLibrary.dll")]
        public static extern int configure_digitizer(int handle, int gEquippedGroups, ref dpp_qdc.BoardParameters parameters);


        // Utility functions
        [DllImport("YourLibrary.dll")]
        public static extern long get_time();

        [DllImport("YourLibrary.dll")]
        public static extern void clear_screen();
    }
}
