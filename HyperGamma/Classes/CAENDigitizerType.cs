using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;


namespace HyperGamma.Classes
{
    internal class CAENDigitizerType
    {
        public const int MAX_UINT16_CHANNEL_SIZE = 64;
        public const int MAX_UINT8_CHANNEL_SIZE = 8;
        public const int MAX_V1724DPP_CHANNEL_SIZE = 8;
        public const int MAX_V1720DPP_CHANNEL_SIZE = 8;
        public const int MAX_V1751DPP_CHANNEL_SIZE = 8;
        public const int MAX_V1730DPP_CHANNEL_SIZE = 16;
        public const int MAX_V1740DPP_CHANNEL_SIZE = 64;
        public const int MAX_X740_GROUP_SIZE = 8;
        public const int MAX_V1730_CHANNEL_SIZE = 16;
        public const int MAX_ZLE_CHANNEL_SIZE = MAX_V1751DPP_CHANNEL_SIZE;
        public const int MAX_X742_CHANNEL_SIZE = 9;
        public const int MAX_X742_GROUP_SIZE = 4;
        public const int MAX_X743_CHANNELS_X_GROUP = 2;
        public const int MAX_V1743_GROUP_SIZE = 8;
        public const int MAX_DT5743_GROUP_SIZE = 4;

        // DPP-specific maximums
        public const int MAX_DPP_CI_CHANNEL_SIZE = MAX_V1720DPP_CHANNEL_SIZE;   // The max number of channels for DPP-CI
        public const int MAX_DPP_PSD_CHANNEL_SIZE = MAX_V1730DPP_CHANNEL_SIZE;  // The max number of channels for DPP-PSD
        public const int MAX_DPP_PHA_CHANNEL_SIZE = MAX_V1730DPP_CHANNEL_SIZE;  // The max number of channels for DPP-PHA
        public const int MAX_DPP_QDC_CHANNEL_SIZE = MAX_V1740DPP_CHANNEL_SIZE;  // The max number of channels for DPP-QDC
        public const int MAX_DPP_CHANNEL_SIZE = MAX_DPP_PSD_CHANNEL_SIZE;       // The max number of channels for generic DPP

        // License
        public const int MAX_LICENSE_DIGITS = 8;
        public const int MAX_LICENSE_LENGTH = MAX_LICENSE_DIGITS * 2 + 1; // The maximum length of License is uint8_t[8];
                                                                          // to plot it as an hex number on a string we need
                                                                          // 2 chars for each uint8_t digit, so 8*2=16. With
                                                                          // the trailing NULL char we need 17 chars.

        // Trace probes
        public const int MAX_SUPPORTED_PROBES = 16; // The maximum number of probes supported by a trace

        /******************************************************************************
        * Digitizer Registers Address Map 
        ******************************************************************************/

        public const int CAEN_DGTZ_MULTI_EVENT_BUFFER = 0x0000;
        public const int CAEN_DGTZ_SAM_EEPROM_ACCESS = 0x100C;
        public const int CAEN_DGTZ_CHANNEL_ZS_THRESHOLD_BASE_ADDRESS = 0x1024;
        public const int CAEN_DGTZ_CHANNEL_ZS_NSAMPLE_BASE_ADDRESS = 0x1028;
        public const int CAEN_DGTZ_CHANNEL_THRESHOLD_BASE_ADDRESS = 0x1080;
        public const int CAEN_DGTZ_CHANNEL_OV_UND_TRSH_BASE_ADDRESS = 0x1084;
        public const int CAEN_DGTZ_CHANNEL_STATUS_BASE_ADDRESS = 0x1088;
        public const int CAEN_DGTZ_CHANNEL_AMC_FPGA_FW_BASE_ADDRESS = 0x108C;
        public const int CAEN_DGTZ_CHANNEL_BUFFER_OCC_BASE_ADDRESS = 0x1094;
        public const int CAEN_DGTZ_CHANNEL_DAC_BASE_ADDRESS = 0x1098;
        public const int CAEN_DGTZ_CHANNEL_GROUP_V1740_BASE_ADDRESS = 0x10A8;
        public const int CAEN_DGTZ_GROUP_FASTTRG_THR_V1742_BASE_ADDRESS = 0x10D4;
        public const int CAEN_DGTZ_GROUP_FASTTRG_DCOFFSET_V1742_BASE_ADDRESS = 0x10DC;
        public const int CAEN_DGTZ_DRS4_FREQUENCY_REG = 0x10D8;

        public const int CAEN_DGTZ_SAM_ENABLE_PULSE_REG = 0x102C;
        public const int CAEN_DGTZ_SAM_TRIGGER_GATE_REG = 0x1038;
        public const int CAEN_DGTZ_SAM_FREQUENCY_REG = 0x1040;
        public const int CAEN_DGTZ_SAM_CHARGE_TRESHOLD_CH0 = 0x1048;
        public const int CAEN_DGTZ_SAM_CHARGE_TRESHOLD_CH1 = 0x104C;
        public const int CAEN_DGTZ_SAM_TRIGGER_REG_ADD = 0x103C;
        public const int CAEN_DGTZ_SAM_FREQUENCY_REG_WRITE = 0x1040;
        public const int CAEN_DGTZ_SAM_CHARGE_LENGTH_CH0 = 0x1080;
        public const int CAEN_DGTZ_SAM_CHARGE_LENGTH_CH1 = 0x10A0;
        public const int CAEN_DGTZ_SAM_REG_ADD = 0x1084;
        public const int CAEN_DGTZ_SAM_REG_VALUE = 0x1028;
        public const int CAEN_DGTZ_SAM_DAC_SPI_DATA_ADD = 0x1054;
        public const int CAEN_DGTZ_SAM_START_CELL_CH0 = 0x1058;
        public const int CAEN_DGTZ_SAM_START_CELL_CH1 = 0x10A4;
        public const int CAEN_DGTZ_SAM_CTRL_ADD = 0x1070;
        public const int CAEN_DGTZ_SAM_EEPROM_WP_ADD = 0x1078;
        public const int CAEN_DGTZ_SAM_START_ACQ_ADD = 0x1018;
        public const int CAEN_DGTZ_SAM_RESET_ACQ_ADD = 0x105C;
        public const int CAEN_DGTZ_SAM_NB_OF_COLS_2_READ_ADD = 0x1044;
        public const int CAEN_DGTZ_SAM_POST_TRIGGER_ADD = 0x1030;
        public const int CAEN_DGTZ_SAM_PULSE_PATTERN_ADD = 0x1034;
        public const int CAEN_DGTZ_SAM_RATE_COUNTERS_CH0 = 0x106C;
        public const int CAEN_DGTZ_SAM_RATE_COUNTERS_CH1 = 0x1094;

        public const int CAEN_DGTZ_BROAD_CH_CTRL_ADD = 0x8000;
        public const int CAEN_DGTZ_BROAD_CH_CONFIGBIT_SET_ADD = 0x8004;
        public const int CAEN_DGTZ_BROAD_CH_CLEAR_CTRL_ADD = 0x8008;
        public const int CAEN_DGTZ_BROAD_NUM_BLOCK_ADD = 0x800C;
        public const int CAEN_DGTZ_CUSTOM_SIZE_REG = 0x8020;
        public const int CAEN_DGTZ_DPP_NUM_EVENTS_PER_AGGREGATE = 0x8034;
        public const int CAEN_DGTZ_DRS4_FREQUENCY_REG_WRITE = 0x80D8;
        public const int CAEN_DGTZ_SAM_BROAD_FREQUENCY_REG_WRITE = 0x8040;
        public const int CAEN_DGTZ_SAM_BROAD_REG_ADD = 0x8084;
        public const int CAEN_DGTZ_SAM_BROAD_REG_VALUE = 0x8028;
        public const int CAEN_DGTZ_SAM_BROAD_DAC_SPI_DATA_ADD = 0x8054;
        public const int CAEN_DGTZ_SAM_BROAD_CTRL_ADD = 0x8070;
        public const int CAEN_DGTZ_SAM_BROAD_PRETRIGGER_ADD = 0x8074;
        public const int CAEN_DGTZ_SAM_BROAD_START_ACQ_ADD = 0x8018;
        public const int CAEN_DGTZ_SAM_BROAD_RESET_ACQ_ADD = 0x805C;
        public const int CAEN_DGTZ_DECIMATION_ADD = 0x8044;
        public const int CAEN_DGTZ_SAM_BROAD_NB_OF_COLS_2_READ_ADD = 0x8044;
        public const int CAEN_DGTZ_SAM_BROAD_POST_TRIGGER_ADD = 0x8030;
        public const int CAEN_DGTZ_SAM_BROAD_PBK_RESET = 0x8010;
        public const int CAEN_DGTZ_SAM_BROAD_PULSE_CHANNELS = 0x801C;
        public const int CAEN_DGTZ_SAM_START_RATE_COUNTERS = 0x8020;
        public const int CAEN_DGTZ_SAM_BROAD_CHIP_RESET = 0x807C;

        public const int CAEN_DGTZ_ACQ_CONTROL_ADD = 0x8100;
        public const int CAEN_DGTZ_ACQ_STATUS_ADD = 0x8104;
        public const int CAEN_DGTZ_SW_TRIGGER_ADD = 0x8108;
        public const int CAEN_DGTZ_TRIGGER_SRC_ENABLE_ADD = 0x810C;
        public const int CAEN_DGTZ_FP_TRIGGER_OUT_ENABLE_ADD = 0x8110;
        public const int CAEN_DGTZ_POST_TRIG_ADD = 0x8114;
        public const int CAEN_DGTZ_FRONT_PANEL_IO_ADD = 0x8118;
        public const int CAEN_DGTZ_FRONT_PANEL_IO_CTRL_ADD = 0x811C;
        public const int CAEN_DGTZ_CH_ENABLE_ADD = 0x8120;
        public const int CAEN_DGTZ_FW_REV_ADD = 0x8124;
        public const int CAEN_DGTZ_DOWNSAMPLE_FACT_ADD = 0x8128;
        public const int CAEN_DGTZ_EVENT_STORED_ADD = 0x812C;
        public const int CAEN_DGTZ_MON_SET_ADD = 0x8138;
        public const int CAEN_DGTZ_SYNC_CMD = 0x813C;
        public const int CAEN_DGTZ_BOARD_INFO_ADD = 0x8140;
        public const int CAEN_DTGZ_EVENT_SIZE_ADD = 0x814C;
        public const int CAEN_DGTZ_MON_MODE_ADD = 0x8144;
        public const int CAEN_DGTZ_ANALOG_MON_ADD = 0x8150;
        public const int CAEN_DGTZ_TRIGGER_VETO_ADD = 0x817C;

        public const int CAEN_DGTZ_VME_CONTROL_ADD = 0xEF00;
        public const int CAEN_DGTZ_VME_STATUS_ADD = 0xEF04;
        public const int CAEN_DGTZ_BOARD_ID_ADD = 0xEF08;
        public const int CAEN_DGTZ_MCST_CBLT_ADD_CTRL_ADD = 0xEF0C;
        public const int CAEN_DGTZ_RELOCATION_ADDRESS_ADD = 0xEF10;
        public const int CAEN_DGTZ_INT_STATUS_ID_ADD = 0xEF14;
        public const int CAEN_DGTZ_INT_EVENT_NUM_ADD = 0xEF18;
        public const int CAEN_DGTZ_BLT_EVENT_NUM_ADD = 0xEF1C;
        public const int CAEN_DGTZ_SCRATCH_ADD = 0xEF20;
        public const int CAEN_DGTZ_SW_RESET_ADD = 0xEF24;
        public const int CAEN_DGTZ_SW_CLEAR_ADD = 0xEF28;
        public const int CAEN_DGTZ_FLASH_EN_ADD = 0xEF2C;
        public const int CAEN_DGTZ_FLASH_DATA_ADD = 0xEF30;
        public const int CAEN_DGTZ_RELOAD_CONFIG_ADD = 0xEF34;

        public const int CAEN_DGTZ_ROM_CHKSUM_ADD = 0xF000;
        public const int CAEN_DGTZ_ROM_CHKSUM_LEN_2_ADD = 0xF004;
        public const int CAEN_DGTZ_ROM_CHKSUM_LEN_1_ADD = 0xF008;
        public const int CAEN_DGTZ_ROM_CHKSUM_LEN_0_ADD = 0xF00C;
        public const int CAEN_DGTZ_ROM_CONST_2_ADD = 0xF010;
        public const int CAEN_DGTZ_ROM_CONST_1_ADD = 0xF014;
        public const int CAEN_DGTZ_ROM_CONST_0_ADD = 0xF018;
        public const int CAEN_DGTZ_ROM_C_CODE_ADD = 0xF01C;
        public const int CAEN_DGTZ_ROM_R_CODE_ADD = 0xF020;
        public const int CAEN_DGTZ_ROM_OUI_2_ADD = 0xF024;
        public const int CAEN_DGTZ_ROM_OUI_1_ADD = 0xF028;
        public const int CAEN_DGTZ_ROM_OUI_0_ADD = 0xF02C;
        public const int CAEN_DGTZ_ROM_VERSION_ADD = 0xF030;
        public const int CAEN_DGTZ_ROM_BOARD_ID_2_ADD = 0xF034;
        public const int CAEN_DGTZ_ROM_BOARD_ID_1_ADD = 0xF038;
        public const int CAEN_DGTZ_ROM_BOARD_ID_0_ADD = 0xF03C;
        public const int CAEN_DGTZ_ROM_REVISION_3_ADD = 0xF040;
        public const int CAEN_DGTZ_ROM_REVISION_2_ADD = 0xF044;
        public const int CAEN_DGTZ_ROM_REVISION_1_ADD = 0xF048;
        public const int CAEN_DGTZ_ROM_REVISION_0_ADD = 0xF04C;
        public const int CAEN_DGTZ_ROM_SERIAL_1_ADD = 0xF080;
        public const int CAEN_DGTZ_ROM_SERIAL_0_ADD = 0xF084;
        public const int CAEN_DGTZ_ROM_VCXO_TYPE_ADD = 0xF088;

        // INDIVIDUAL CHANNEL ADDRESSING
        /// <summary>Input DC offset adjust Register Individual Address</summary>
        public static int CAEN_DGTZ_InputDCOffsetReg_Ch(int x) => 0x1098 | (x << 8);

        /// <summary>Channel FW Revision Register Individual Address</summary>
        public static int CAEN_DGTZ_ChannelFWRevisionReg_Ch(int x) => 0x108C | (x << 8);

        /// <summary>DPP1 Param Register Individual Address</summary>
        public static int CAEN_DGTZ_DPP1Reg_Ch(int x) => 0x1024 | (x << 8);

        /// <summary>DPP2 Param Register Individual Address</summary>
        public static int CAEN_DGTZ_DPP2Reg_Ch(int x) => 0x1028 | (x << 8);

        /// <summary>DPP3 Param Register Individual Address</summary>
        public static int CAEN_DGTZ_DPP3Reg_Ch(int x) => 0x102C | (x << 8);

        // FIRMWARE CODES
        public const int STANDARD_FW_CODE = 0x00;     // Standard Firmware
        public const int V1724_DPP_PHA_CODE = 0x80;   // DPP-PHA for x724 boards
        public const int V1720_DPP_CI_CODE = 0x82;    // DPP-CI for x720 boards
        public const int V1720_DPP_PSD_CODE = 0x83;   // DPP-PSD for x720 boards
        public const int V1751_DPP_PSD_CODE = 0x84;   // DPP-PSD for x751 boards
        public const int V1751_DPP_ZLE_CODE = 0x85;   // DPP-ZLE for x751 boards
        public const int V1743_DPP_CI_CODE = 0x86;    // DPP-PSD for x743 boards
        public const int V1740_DPP_QDC_CODE = 0x87;   // DPP-QDC for x740 boards
        public const int V1730_DPP_PSD_CODE = 0x88;   // DPP-PSD for x730 boards
        public const int V1724_DPP_DAW_CODE = 0x89;   // DPP-DAW for x724 boards
        public const int V1730_DPP_PHA_CODE = 0x8B;   // DPP-PHA for x730 boards
        public const int V1730_DPP_ZLE_CODE = 0x8C;   // DPP-ZLE for x730 boards
        public const int V1730_DPP_DAW_CODE = 0x8D;   // DPP-DAW for x730 boards

        /*###########################################################################*/
        /*
        ** ErrorCode
        */
        /*###########################################################################*/
        public enum CAEN_DGTZ_ErrorCode : long
        {
            CAEN_DGTZ_Success = 0L,   // Operation completed successfully
            CAEN_DGTZ_CommError = -1L,  // Communication error
            CAEN_DGTZ_GenericError = -2L,  // Unspecified error
            CAEN_DGTZ_InvalidParam = -3L,  // Invalid parameter
            CAEN_DGTZ_InvalidLinkType = -4L,  // Invalid Link Type
            CAEN_DGTZ_InvalidHandle = -5L,  // Invalid device handle
            CAEN_DGTZ_MaxDevicesError = -6L,  // Maximum number of devices exceeded
            CAEN_DGTZ_BadBoardType = -7L,  // Operation not allowed on this type of board
            CAEN_DGTZ_BadInterruptLev = -8L,  // Interrupt level not allowed
            CAEN_DGTZ_BadEventNumber = -9L,  // Bad event number
            CAEN_DGTZ_ReadDeviceRegisterFail = -10L, // Failed to read device register
            CAEN_DGTZ_WriteDeviceRegisterFail = -11L, // Failed to write device register
            CAEN_DGTZ_InvalidChannelNumber = -13L, // Invalid channel number
            CAEN_DGTZ_ChannelBusy = -14L, // Channel is busy
            CAEN_DGTZ_FPIOModeInvalid = -15L, // Invalid FPIO mode
            CAEN_DGTZ_WrongAcqMode = -16L, // Wrong acquisition mode
            CAEN_DGTZ_FunctionNotAllowed = -17L, // Function not allowed for this module
            CAEN_DGTZ_Timeout = -18L, // Communication timeout
            CAEN_DGTZ_InvalidBuffer = -19L, // Invalid buffer
            CAEN_DGTZ_EventNotFound = -20L, // Event not found
            CAEN_DGTZ_InvalidEvent = -21L, // Invalid event
            CAEN_DGTZ_OutOfMemory = -22L, // Out of memory
            CAEN_DGTZ_CalibrationError = -23L, // Failed to calibrate the board
            CAEN_DGTZ_DigitizerNotFound = -24L, // Failed to open digitizer
            CAEN_DGTZ_DigitizerAlreadyOpen = -25L, // Digitizer already open
            CAEN_DGTZ_DigitizerNotReady = -26L, // Digitizer not ready to operate
            CAEN_DGTZ_InterruptNotConfigured = -27L, // Digitizer IRQ not configured
            CAEN_DGTZ_DigitizerMemoryCorrupted = -28L, // Flash memory corrupted
            CAEN_DGTZ_DPPFirmwareNotSupported = -29L, // Unsupported DPP firmware
            CAEN_DGTZ_InvalidLicense = -30L, // Invalid firmware license
            CAEN_DGTZ_InvalidDigitizerStatus = -31L, // Digitizer in corrupted status
            CAEN_DGTZ_UnsupportedTrace = -32L, // Unsupported trace
            CAEN_DGTZ_InvalidProbe = -33L, // Unsupported probe for given trace
            CAEN_DGTZ_UnsupportedBaseAddress = -34L, // Unsupported base address

            CAEN_DGTZ_NotYetImplemented = -99L  // Not yet implemented
        }
        public const int CAEN_DGTZ_MAX_CHANNEL = MAX_V1730_CHANNEL_SIZE;


        /*###########################################################################*/
        /*
        ** ConnectionType
        */
        /*###########################################################################*/

        public enum CAEN_DGTZ_ConnectionType : long
        {
            CAEN_DGTZ_USB = 0L,
            CAEN_DGTZ_OpticalLink = 1L,
            CAEN_DGTZ_USB_A4818_V2718 = 2L,
            CAEN_DGTZ_USB_A4818_V3718 = 3L,
            CAEN_DGTZ_USB_A4818_V4718 = 4L,
            CAEN_DGTZ_USB_A4818 = 5L,
            CAEN_DGTZ_ETH_V4718 = 6L,
            CAEN_DGTZ_USB_V4718 = 7L
        }

        /* Digitizers Model */
        public enum CAEN_DGTZ_BoardModel_t : long
        {
            CAEN_DGTZ_V1724 = 0L,
            CAEN_DGTZ_V1721 = 1L,
            CAEN_DGTZ_V1731 = 2L,
            CAEN_DGTZ_V1720 = 3L,
            CAEN_DGTZ_V1740 = 4L,
            CAEN_DGTZ_V1751 = 5L,
            CAEN_DGTZ_DT5724 = 6L,
            CAEN_DGTZ_DT5721 = 7L,
            CAEN_DGTZ_DT5731 = 8L,
            CAEN_DGTZ_DT5720 = 9L,
            CAEN_DGTZ_DT5740 = 10L,
            CAEN_DGTZ_DT5751 = 11L,
            CAEN_DGTZ_N6724 = 12L,
            CAEN_DGTZ_N6721 = 13L,
            CAEN_DGTZ_N6731 = 14L,
            CAEN_DGTZ_N6720 = 15L,
            CAEN_DGTZ_N6740 = 16L,
            CAEN_DGTZ_N6751 = 17L,
            CAEN_DGTZ_DT5742 = 18L,
            CAEN_DGTZ_N6742 = 19L,
            CAEN_DGTZ_V1742 = 20L,
            CAEN_DGTZ_DT5780 = 21L,
            CAEN_DGTZ_N6780 = 22L,
            CAEN_DGTZ_V1780 = 23L,
            CAEN_DGTZ_DT5761 = 24L,
            CAEN_DGTZ_N6761 = 25L,
            CAEN_DGTZ_V1761 = 26L,
            CAEN_DGTZ_DT5743 = 27L,
            CAEN_DGTZ_N6743 = 28L,
            CAEN_DGTZ_V1743 = 29L,
            CAEN_DGTZ_DT5730 = 30L,
            CAEN_DGTZ_N6730 = 31L,
            CAEN_DGTZ_V1730 = 32L,
            CAEN_DGTZ_DT5790 = 33L,
            CAEN_DGTZ_N6790 = 34L,
            CAEN_DGTZ_V1790 = 35L,
            CAEN_DGTZ_DT5781 = 36L,
            CAEN_DGTZ_N6781 = 37L,
            CAEN_DGTZ_V1781 = 38L,
            CAEN_DGTZ_DT5725 = 39L,
            CAEN_DGTZ_N6725 = 40L,
            CAEN_DGTZ_V1725 = 41L,
            CAEN_DGTZ_V1782 = 42L
        }

        public enum CAEN_DGTZ_BoardFormFactor_t : long
        {
            CAEN_DGTZ_VME64_FORM_FACTOR = 0L,
            CAEN_DGTZ_VME64X_FORM_FACTOR = 1L,
            CAEN_DGTZ_DESKTOP_FORM_FACTOR = 2L,
            CAEN_DGTZ_NIM_FORM_FACTOR = 3L
        }

        public enum CAEN_DGTZ_BoardFamilyCode_t : long
        {
            CAEN_DGTZ_XX724_FAMILY_CODE = 0L,
            CAEN_DGTZ_XX721_FAMILY_CODE = 1L,
            CAEN_DGTZ_XX731_FAMILY_CODE = 2L,
            CAEN_DGTZ_XX720_FAMILY_CODE = 3L,
            CAEN_DGTZ_XX740_FAMILY_CODE = 4L,
            CAEN_DGTZ_XX751_FAMILY_CODE = 5L,
            CAEN_DGTZ_XX742_FAMILY_CODE = 6L,
            CAEN_DGTZ_XX780_FAMILY_CODE = 7L,
            CAEN_DGTZ_XX761_FAMILY_CODE = 8L,
            CAEN_DGTZ_XX743_FAMILY_CODE = 9L,
            // Skipped: 10
            CAEN_DGTZ_XX730_FAMILY_CODE = 11L,
            CAEN_DGTZ_XX790_FAMILY_CODE = 12L,
            CAEN_DGTZ_XX781_FAMILY_CODE = 13L,
            CAEN_DGTZ_XX725_FAMILY_CODE = 14L,
            CAEN_DGTZ_XX782_FAMILY_CODE = 16L
        }

        public enum CAEN_DGTZ_DPP_PARAMETER_t : long
        {
            CAEN_DGTZ_DPP_Param_m = 0L,
            CAEN_DGTZ_DPP_Param_M = 1L,
            CAEN_DGTZ_DPP_Param_Delta1 = 2L,
            CAEN_DGTZ_DPP_Param_a = 3L,
            CAEN_DGTZ_DPP_Param_b = 4L,
            CAEN_DGTZ_DPP_Param_NSBaseline = 5L,
            CAEN_DGTZ_DPP_Param_shf = 6L,
            CAEN_DGTZ_DPP_Param_k = 7L,
            CAEN_DGTZ_DPP_Param_NSPeakMean = 8L,
            CAEN_DGTZ_DPP_Param_FlatTopDelay = 9L,
            CAEN_DGTZ_DPP_Param_Decimation = 10L,
            CAEN_DGTZ_DPP_Param_TrgThreshold = 11L,
            CAEN_DGTZ_DPP_Param_TrgWinOffset = 12L,
            CAEN_DGTZ_DPP_Param_TrgWinWidth = 13L,
            CAEN_DGTZ_DPP_Param_DigitalGain = 14L,
            CAEN_DGTZ_DPP_Param_GateWidth = 15L,
            CAEN_DGTZ_DPP_Param_PreGate = 16L,
            CAEN_DGTZ_DPP_Param_HoldOffTime = 17L,
            CAEN_DGTZ_DPP_Param_BslThreshold = 18L,
            CAEN_DGTZ_DPP_Param_NoFlatTime = 19L,
            CAEN_DGTZ_DPP_Param_GateMode = 20L,
            CAEN_DGTZ_DPP_Param_InvertInput = 21L
        }

        public enum CAEN_DGTZ_FrontPanelIOModes : long
        {
            CAEN_DGTZ_FPIO_MODES_GPIO = 0L,
            CAEN_DGTZ_FPIO_MODES_PROGIO = 1L,
            CAEN_DGTZ_FPIO_MODES_PATTERN = 2L
        }

        public enum CAEN_DGTZ_TriggerMode_t : long
        {
            CAEN_DGTZ_TRGMODE_DISABLED = 0L,
            CAEN_DGTZ_TRGMODE_EXTOUT_ONLY = 2L,
            CAEN_DGTZ_TRGMODE_ACQ_ONLY = 1L,
            CAEN_DGTZ_TRGMODE_ACQ_AND_EXTOUT = 3L
        }

        public enum CAEN_DGTZ_OutputSignalMode_t : long
        {
            CAEN_DGTZ_TRIGGER = 0L,
            CAEN_DGTZ_FASTTRG_ALL = 1L,
            CAEN_DGTZ_FASTTRG_ACCEPTED = 2L,
            CAEN_DGTZ_BUSY = 3L,
            CAEN_DGTZ_CLK_OUT = 4L,
            CAEN_DGTZ_RUN = 5L,
            CAEN_DGTZ_TRGPULSE = 6L,
            CAEN_DGTZ_OVERTHRESHOLD = 7L
        }

        public enum CAEN_DGTZ_ZS_Mode_t : long
        {
            CAEN_DGTZ_ZS_NO = 0L,
            CAEN_DGTZ_ZS_INT = 1L,
            CAEN_DGTZ_ZS_ZLE = 2L,
            CAEN_DGTZ_ZS_AMP = 3L
        }

        public enum CAEN_DGTZ_EnaDis_t : long
        {
            CAEN_DGTZ_ENABLE = 1L,
            CAEN_DGTZ_DISABLE = 0L
        }

        public enum CAEN_DGTZ_ThresholdWeight_t : long
        {
            CAEN_DGTZ_ZS_FINE = 0L,
            CAEN_DGTZ_ZS_COARSE = 1L
        }

        public enum CAEN_DGTZ_AcqMode_t : long
        {
            CAEN_DGTZ_SW_CONTROLLED = 0L,
            CAEN_DGTZ_S_IN_CONTROLLED = 1L,
            CAEN_DGTZ_FIRST_TRG_CONTROLLED = 2L,
            CAEN_DGTZ_LVDS_CONTROLLED = 3L
        }

        public enum CAEN_DGTZ_AnalogMonitorOutputMode_t : long
        {
            CAEN_DGTZ_AM_TRIGGER_MAJORITY = 0L,
            CAEN_DGTZ_AM_TEST = 1L,
            CAEN_DGTZ_AM_ANALOG_INSPECTION = 2L,
            CAEN_DGTZ_AM_BUFFER_OCCUPANCY = 3L,
            CAEN_DGTZ_AM_VOLTAGE_LEVEL = 4L
        }

        public enum CAEN_DGTZ_AnalogMonitorMagnify_t : long
        {
            CAEN_DGTZ_AM_MAGNIFY_1X = 0L,
            CAEN_DGTZ_AM_MAGNIFY_2X = 1L,
            CAEN_DGTZ_AM_MAGNIFY_4X = 2L,
            CAEN_DGTZ_AM_MAGNIFY_8X = 3L
        }

        public enum CAEN_DGTZ_AnalogMonitorInspectorInverter_t : long
        {
            CAEN_DGTZ_AM_INSPECTORINVERTER_P_1X = 0L,
            CAEN_DGTZ_AM_INSPECTORINVERTER_N_1X = 1L
        }

        public enum CAEN_DGTZ_IRQMode_t : long
        {
            CAEN_DGTZ_IRQ_MODE_RORA = 0L,
            CAEN_DGTZ_IRQ_MODE_ROAK = 1L
        }

        public enum CAEN_DGTZ_IRQState_t : long
        {
            CAEN_DGTZ_IRQ_DISABLED = 0L,
            CAEN_DGTZ_IRQ_ENABLED_OPTICAL = 1L,
            CAEN_DGTZ_IRQ_ENABLED_VME_RORA = 1L,
            CAEN_DGTZ_IRQ_ENABLED_VME_ROAK = 2L
        }

        public enum CAEN_DGTZ_ReadMode_t : long
        {
            CAEN_DGTZ_SLAVE_TERMINATED_READOUT_MBLT = 0L,
            CAEN_DGTZ_SLAVE_TERMINATED_READOUT_2eVME = 1L,
            CAEN_DGTZ_SLAVE_TERMINATED_READOUT_2eSST = 2L,
            CAEN_DGTZ_POLLING_MBLT = 3L,
            CAEN_DGTZ_POLLING_2eVME = 4L,
            CAEN_DGTZ_POLLING_2eSST = 5L
        }

        public enum CAEN_DGTZ_DPP_AcqMode_t : long
        {
            CAEN_DGTZ_DPP_ACQ_MODE_Oscilloscope = 0L,
            CAEN_DGTZ_DPP_ACQ_MODE_List = 1L,
            CAEN_DGTZ_DPP_ACQ_MODE_Mixed = 2L
        }

        public enum CAEN_DGTZ_DPP_CI_GPO_SEL_t : long
        {
            CAEN_DGTZ_DPP_CI_GPO_Gate = 0L,
            CAEN_DGTZ_DPP_CI_GPO_Discri = 1L,
            CAEN_DGTZ_DPP_CI_GPO_Coincidence = 2L
        }

        public enum CAEN_DGTZ_DPP_Channel_t : long
        {
            CAEN_DGTZ_DPP_Channel_0 = 0L,
            CAEN_DGTZ_DPP_Channel_1 = 1L,
            CAEN_DGTZ_DPP_Channel_2 = 2L,
            CAEN_DGTZ_DPP_Channel_3 = 3L,
            CAEN_DGTZ_DPP_Channel_4 = 4L,
            CAEN_DGTZ_DPP_Channel_5 = 5L,
            CAEN_DGTZ_DPP_Channel_6 = 6L,
            CAEN_DGTZ_DPP_Channel_7 = 7L,
            CAEN_DGTZ_DPP_Channel_ALL = 255L
        }

        /*! 
         * \brief Defines whether to include an additional virtual analog probe in the readout data
         *        at the cost of halving the resolution of the first
         */

        public enum CAEN_DGTZ_DPP_VirtualProbe_t : long
        {
            CAEN_DGTZ_DPP_VIRTUALPROBE_SINGLE = 0L,
            CAEN_DGTZ_DPP_VIRTUALPROBE_DUAL = 1L
        }

        /*! 
         * \brief Defines the digital signals that can be carried by the digital probe
         *        in the readout data of the DPP-PHA
         */
        public enum CAEN_DGTZ_DPP_PHA_DigitalProbe_t : long
        {
            CAEN_DGTZ_DPP_PHA_DIGITAL_PROBE_trgWin = 0L,
            CAEN_DGTZ_DPP_PHA_DIGITAL_PROBE_Armed = 1L,
            CAEN_DGTZ_DPP_PHA_DIGITAL_PROBE_PkRun = 2L,
            CAEN_DGTZ_DPP_PHA_DIGITAL_PROBE_PURFlag = 3L,
            CAEN_DGTZ_DPP_PHA_DIGITAL_PROBE_Peaking = 4L,
            CAEN_DGTZ_DPP_PHA_DIGITAL_PROBE_TVAW = 5L,
            CAEN_DGTZ_DPP_PHA_DIGITAL_PROBE_BLHoldoff = 6L,
            CAEN_DGTZ_DPP_PHA_DIGITAL_PROBE_TRGHoldoff = 7L,
            CAEN_DGTZ_DPP_PHA_DIGITAL_PROBE_TRGVal = 8L,
            CAEN_DGTZ_DPP_PHA_DIGITAL_PROBE_ACQVeto = 9L,
            CAEN_DGTZ_DPP_PHA_DIGITAL_PROBE_BFMVeto = 10L,
            CAEN_DGTZ_DPP_PHA_DIGITAL_PROBE_ExtTRG = 11L
        }

        /*! 
         * \brief Defines the signals that can be carried by the virtual analog probe 1
         *        in the readout data of the DPP-PHA
         */
        public enum CAEN_DGTZ_DPP_PHA_VirtualProbe1_t : long
        {
            CAEN_DGTZ_DPP_PHA_VIRTUALPROBE1_Input = 0L,
            CAEN_DGTZ_DPP_PHA_VIRTUALPROBE1_Delta = 1L,
            CAEN_DGTZ_DPP_PHA_VIRTUALPROBE1_Delta2 = 2L,
            CAEN_DGTZ_DPP_PHA_VIRTUALPROBE1_trapezoid = 3L
        }

        /*! 
         * \brief Defines the signals that can be carried by the virtual analog probe 2
         *        in the readout data of the DPP-PHA
         */
        public enum CAEN_DGTZ_DPP_PHA_VirtualProbe2_t : long
        {
            CAEN_DGTZ_DPP_PHA_VIRTUALPROBE2_Input = 0L,
            CAEN_DGTZ_DPP_PHA_VIRTUALPROBE2_S3 = 1L,
            CAEN_DGTZ_DPP_PHA_VIRTUALPROBE2_DigitalCombo = 2L,
            CAEN_DGTZ_DPP_PHA_VIRTUALPROBE2_trapBaseline = 3L,
            CAEN_DGTZ_DPP_PHA_VIRTUALPROBE2_None = 4L
        }

        /*! 
         * \brief Defines the signals that can be carried by the virtual analog probe
         *        in the readout data of the DPP-CI version 2
         */
        public enum CAEN_DGTZ_DPP_CI_VirtualProbe_t : long
        {
            CAEN_DGTZ_DPP_CI_VIRTUALPROBE_Baseline = 0L
        }

        /*! 
         * \brief Defines the signals that can be carried by the digital probe 1
         *        in the readout data of the DPP-CI version 2
         */
        public enum CAEN_DGTZ_DPP_CI_DigitalProbe1_t : long
        {
            /************************************************************
            *  WARNING WARNING WARNING WARNING WARNING WARNING WARNING  *
            *  The following values are valid for the following DPP-CI  *
            *  Firmwares:                                               *
            *       x720 Boards: AMC_REL <= 130.20                      *
            *  For newer firmwares, use the values marked with 'R22' in *
            *  the name.                                                *
            *  WARNING WARNING WARNING WARNING WARNING WARNING WARNING  *
            ************************************************************/
            CAEN_DGTZ_DPP_CI_DIGITALPROBE1_BlOutSafeBand = 0L,
            CAEN_DGTZ_DPP_CI_DIGITALPROBE1_BlTimeout = 1L,
            CAEN_DGTZ_DPP_CI_DIGITALPROBE1_CoincidenceMet = 2L,
            CAEN_DGTZ_DPP_CI_DIGITALPROBE1_Tvaw = 3L,

            /************************************************************
            *  WARNING WARNING WARNING WARNING WARNING WARNING WARNING  *
            *  The following values are valid for the following DPP-CI  *
            *  Firmwares:                                               *
            *       x720 Boards: AMC_REL >= 130.22                      *
            *  For older firmwares, use the values above.               *
            *  WARNING WARNING WARNING WARNING WARNING WARNING WARNING  *
            ************************************************************/
            CAEN_DGTZ_DPP_CI_DIGITALPROBE1_R22_ExtTrg = 4L,
            CAEN_DGTZ_DPP_CI_DIGITALPROBE1_R22_OverThr = 5L,
            CAEN_DGTZ_DPP_CI_DIGITALPROBE1_R22_TrigOut = 6L,
            CAEN_DGTZ_DPP_CI_DIGITALPROBE1_R22_CoincWin = 7L,
            CAEN_DGTZ_DPP_CI_DIGITALPROBE1_R22_Coincidence = 9L
        }

        /*! 
         * \brief Defines the signals that can be carried by the digital probe 2
         *        in the readout data of the DPP-CI version 2
         */
        public enum CAEN_DGTZ_DPP_CI_DigitalProbe2_t : long
        {
            /************************************************************
            *  WARNING WARNING WARNING WARNING WARNING WARNING WARNING  *
            *  The following values are valid for the following DPP-CI  *
            *  Firmwares:                                               *
            *       x720 Boards: AMC_REL <= 130.20                      *
            *  For newer firmwares, use the values marked with 'R22' in *
            *  the name.                                                *
            *  WARNING WARNING WARNING WARNING WARNING WARNING WARNING  *
            ************************************************************/
            CAEN_DGTZ_DPP_CI_DIGITALPROBE2_BlOutSafeBand = 0L,
            CAEN_DGTZ_DPP_CI_DIGITALPROBE2_BlTimeout = 1L,
            CAEN_DGTZ_DPP_CI_DIGITALPROBE2_CoincidenceMet = 2L,
            CAEN_DGTZ_DPP_CI_DIGITALPROBE2_Tvaw = 3L,

            /************************************************************
            *  WARNING WARNING WARNING WARNING WARNING WARNING WARNING  *
            *  The following values are valid for the following DPP-CI  *
            *  Firmwares:                                               *
            *       x720 Boards: AMC_REL >= 130.22                      *
            *  For older firmwares, use the values above.               *
            *  WARNING WARNING WARNING WARNING WARNING WARNING WARNING  *
            ************************************************************/
            CAEN_DGTZ_DPP_CI_DIGITALPROBE2_R22_OverThr = 5L,
            CAEN_DGTZ_DPP_CI_DIGITALPROBE2_R22_TrgVal = 6L,
            CAEN_DGTZ_DPP_CI_DIGITALPROBE2_R22_TrgHO = 7L,
            CAEN_DGTZ_DPP_CI_DIGITALPROBE2_R22_Coincidence = 9L
        }

        /*! 
         * \brief Defines the signals that can be carried by the virtual analog probe
         *        in the readout data of the DPP-PSD
         */
        public enum CAEN_DGTZ_DPP_PSD_VirtualProbe_t : long
        {
            CAEN_DGTZ_DPP_PSD_VIRTUALPROBE_Baseline = 0L,
            CAEN_DGTZ_DPP_PSD_VIRTUALPROBE_Threshold = 1L
        }

        /*! 
         * \brief Defines the signals that can be carried by the digital probe 1
         *        in the readout data of the DPP-PSD
         */
        public enum CAEN_DGTZ_DPP_PSD_DigitalProbe1_t : long
        {
            /************************************************************
            *  WARNING WARNING WARNING WARNING WARNING WARNING WARNING  *
            *  The following values are valid for the following DPP-PSD *
            *  Firmwares:                                               *
            *       x720 Boards: AMC_REL <= 131.5                       *
            *       x751 Boards: AMC_REL <= 132.5                       *
            *  For newer firmwares, use the values marked with 'R6' in  *
            *  the name.                                                *
            *  WARNING WARNING WARNING WARNING WARNING WARNING WARNING  *
            ************************************************************/

            /* x720 Digital Probes Types */
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE1_Armed = 0L,
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE1_Trigger = 1L,
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE1_ChargeReady = 2L,
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE1_PileUp = 3L,
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE1_BlOutSafeBand = 4L,
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE1_BlTimeout = 5L,
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE1_CoincidenceMet = 6L,
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE1_Tvaw = 7L,

            /* x751 Digital Probes Types */
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE1_OverThr = 8L,
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE1_GateShort = 9L,
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE1_None = 10L,

            /************************************************************
            *  WARNING WARNING WARNING WARNING WARNING WARNING WARNING  *
            *  The following values are valid for the following DPP-PSD *
            *  Firmwares:                                               *
            *       x720 Boards: AMC_REL >= 131.6                       *
            *       x751 Boards: AMC_REL >= 132.6                       *
            *  For older firmwares, use the values above.               *
            *  WARNING WARNING WARNING WARNING WARNING WARNING WARNING  *
            ************************************************************/
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE1_R6_ExtTrg = 11L, // x720 only
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE1_R6_OverThr = 12L,
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE1_R6_TrigOut = 13L,
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE1_R6_CoincWin = 14L,
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE1_R6_PileUp = 15L,
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE1_R6_Coincidence = 16L,
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE1_R6_GateLong = 17L
        }

        /*! 
         * \brief Defines the signals that can be carried by the digital probe 2
         *        in the readout data of the DPP-PSD
         */
        public enum CAEN_DGTZ_DPP_PSD_DigitalProbe2_t : long
        {
            /************************************************************
            *  WARNING WARNING WARNING WARNING WARNING WARNING WARNING  *
            *  The following values are valid for the following DPP-PSD *
            *  Firmwares:                                               *
            *       x720 Boards: AMC_REL <= 131.5                       *
            *       x751 Boards: AMC_REL <= 132.5                       *
            *  For newer firmwares, use the values marked with 'R6' in  *
            *  the name.                                                *
            *  WARNING WARNING WARNING WARNING WARNING WARNING WARNING  *
            ************************************************************/

            // x720 Digital Probes Types
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE2_Armed = 0L,
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE2_Trigger = 1L,
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE2_ChargeReady = 2L,
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE2_PileUp = 3L,
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE2_BlOutSafeBand = 4L,
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE2_BlTimeout = 5L,
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE2_CoincidenceMet = 6L,
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE2_Tvaw = 7L,

            // x751 Digital Probes Types
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE2_GateShort = 8L,
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE2_GateLong = 9L,
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE2_None = 10L,

            /************************************************************
            *  WARNING WARNING WARNING WARNING WARNING WARNING WARNING  *
            *  The following values are valid for the following DPP-PSD *
            *  Firmwares:                                               *
            *       x720 Boards: AMC_REL >= 131.6                       *
            *       x751 Boards: AMC_REL >= 132.6                       *
            *  For older firmwares, use the values above.               *
            *  WARNING WARNING WARNING WARNING WARNING WARNING WARNING  *
            ************************************************************/

            CAEN_DGTZ_DPP_PSD_DIGITALPROBE2_R6_GateShort = 11L,
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE2_R6_OverThr = 12L,
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE2_R6_TrgVal = 13L,
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE2_R6_TrgHO = 14L,
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE2_R6_PileUp = 15L,
            CAEN_DGTZ_DPP_PSD_DIGITALPROBE2_R6_Coincidence = 16L
        }

        // Analog & Digital Trace identifiers
        public const int ANALOG_TRACE_1 = 0;
        public const int ANALOG_TRACE_2 = 1;
        public const int DIGITAL_TRACE_1 = 2;
        public const int DIGITAL_TRACE_2 = 3;
        public const int DIGITAL_TRACE_3 = 4;
        public const int DIGITAL_TRACE_4 = 5;

        // Virtual Probe identifiers
        public const int CAEN_DGTZ_DPP_VIRTUALPROBE_Invalid = -1;
        public const int CAEN_DGTZ_DPP_VIRTUALPROBE_Input = 0;
        public const int CAEN_DGTZ_DPP_VIRTUALPROBE_Delta = 1;
        public const int CAEN_DGTZ_DPP_VIRTUALPROBE_Delta2 = 2;
        public const int CAEN_DGTZ_DPP_VIRTUALPROBE_Trapezoid = 3;
        public const int CAEN_DGTZ_DPP_VIRTUALPROBE_TrapezoidReduced = 4;
        public const int CAEN_DGTZ_DPP_VIRTUALPROBE_Baseline = 5;
        public const int CAEN_DGTZ_DPP_VIRTUALPROBE_Threshold = 6;
        public const int CAEN_DGTZ_DPP_VIRTUALPROBE_CFD = 7;
        public const int CAEN_DGTZ_DPP_VIRTUALPROBE_SmoothedInput = 8;
        public const int CAEN_DGTZ_DPP_VIRTUALPROBE_None = 9;

        // Digital Probe identifiers
        public const int CAEN_DGTZ_DPP_DIGITALPROBE_TRGWin = 10;
        public const int CAEN_DGTZ_DPP_DIGITALPROBE_Armed = 11;
        public const int CAEN_DGTZ_DPP_DIGITALPROBE_PkRun = 12;
        public const int CAEN_DGTZ_DPP_DIGITALPROBE_Peaking = 13;
        public const int CAEN_DGTZ_DPP_DIGITALPROBE_CoincWin = 14;
        public const int CAEN_DGTZ_DPP_DIGITALPROBE_BLHoldoff = 15;
        public const int CAEN_DGTZ_DPP_DIGITALPROBE_TRGHoldoff = 16;
        public const int CAEN_DGTZ_DPP_DIGITALPROBE_TRGVal = 17;
        public const int CAEN_DGTZ_DPP_DIGITALPROBE_ACQVeto = 18;
        public const int CAEN_DGTZ_DPP_DIGITALPROBE_BFMVeto = 19;
        public const int CAEN_DGTZ_DPP_DIGITALPROBE_ExtTRG = 20;
        public const int CAEN_DGTZ_DPP_DIGITALPROBE_OverThr = 21;
        public const int CAEN_DGTZ_DPP_DIGITALPROBE_TRGOut = 22;
        public const int CAEN_DGTZ_DPP_DIGITALPROBE_Coincidence = 23;
        public const int CAEN_DGTZ_DPP_DIGITALPROBE_PileUp = 24;
        public const int CAEN_DGTZ_DPP_DIGITALPROBE_Gate = 25;
        public const int CAEN_DGTZ_DPP_DIGITALPROBE_GateShort = 26;
        public const int CAEN_DGTZ_DPP_DIGITALPROBE_Trigger = 27;
        public const int CAEN_DGTZ_DPP_DIGITALPROBE_None = 28;
        public const int CAEN_DGTZ_DPP_DIGITALPROBE_BLFreeze = 29;
        public const int CAEN_DGTZ_DPP_DIGITALPROBE_Busy = 30;
        public const int CAEN_DGTZ_DPP_DIGITALPROBE_PrgVeto = 31;

        public enum CAEN_DGTZ_DPP_SaveParam_t
        {
            /*! Only energy (DPP-PHA) or charge (DPP-PSD/DPP-CI v2) is returned */
            CAEN_DGTZ_DPP_SAVE_PARAM_EnergyOnly = 0,

            /*! Only time is returned */
            CAEN_DGTZ_DPP_SAVE_PARAM_TimeOnly = 1,

            /*! Both energy/charge and time are returned */
            CAEN_DGTZ_DPP_SAVE_PARAM_EnergyAndTime = 2,

            /*! \deprecated On DPP-PSD and DPP-CI use CAEN_DGTZ_DPP_SAVE_PARAM_EnergyAndTime */
            CAEN_DGTZ_DPP_SAVE_PARAM_ChargeAndTime = 4,

            /*! No histogram data is returned */
            CAEN_DGTZ_DPP_SAVE_PARAM_None = 3
        }

        public enum CAEN_DGTZ_IOLevel_t
        {
            CAEN_DGTZ_IOLevel_NIM = 0,
            CAEN_DGTZ_IOLevel_TTL = 1
        }

        public enum CAEN_DGTZ_DRS4Frequency_t
        {
            CAEN_DGTZ_DRS4_5GHz = 0,
            CAEN_DGTZ_DRS4_2_5GHz = 1,
            CAEN_DGTZ_DRS4_1GHz = 2,
            CAEN_DGTZ_DRS4_750MHz = 3,
            _CAEN_DGTZ_DRS4_COUNT_ = 4
        }

        public enum CAEN_DGTZ_SAMFrequency_t
        {
            CAEN_DGTZ_SAM_3_2GHz = 0,
            CAEN_DGTZ_SAM_1_6GHz = 1,
            CAEN_DGTZ_SAM_800MHz = 2,
            CAEN_DGTZ_SAM_400MHz = 3
        }

        /*! 
         * \brief Defines the available synchronization modes to be set with CAEN_DGTZ_SetDPPRunSynchronizationMode
         */
        public enum CAEN_DGTZ_RunSyncMode_t
        {
            CAEN_DGTZ_RUN_SYNC_Disabled = 0,
            CAEN_DGTZ_RUN_SYNC_TrgOutTrgInDaisyChain = 1,
            CAEN_DGTZ_RUN_SYNC_TrgOutSinDaisyChain = 2,
            CAEN_DGTZ_RUN_SYNC_SinFanout = 3,
            CAEN_DGTZ_RUN_SYNC_GpioGpioDaisyChain = 4
        }

        public enum CAEN_DGTZ_TriggerPolarity_t
        {
            CAEN_DGTZ_TriggerOnRisingEdge = 0,
            CAEN_DGTZ_TriggerOnFallingEdge = 1
        }

        public enum CAEN_DGTZ_PulsePolarity_t
        {
            CAEN_DGTZ_PulsePolarityPositive = 0,
            CAEN_DGTZ_PulsePolarityNegative = 1
        }

        public enum CAEN_DGTZ_SAMPulseSourceType_t
        {
            CAEN_DGTZ_SAMPulseSoftware = 0,
            CAEN_DGTZ_SAMPulseCont = 1
        }

        public enum CAEN_DGTZ_AcquisitionMode_t
        {
            CAEN_DGTZ_AcquisitionMode_STANDARD = 0,
            CAEN_DGTZ_AcquisitionMode_DPP_CI = 1
        }

        public enum CAEN_DGTZ_TrigerLogic_t
        {
            CAEN_DGTZ_LOGIC_OR = 0,
            CAEN_DGTZ_LOGIC_AND = 1,
            CAEN_DGTZ_LOGIC_MAJORITY = 2
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public struct CAEN_DGTZ_BoardInfo_t
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 12)]
            public string ModelName;

            public uint Model;
            public uint Channels;
            public uint FormFactor;
            public uint FamilyCode;

            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 20)]
            public string ROC_FirmwareRel;

            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 40)]
            public string AMC_FirmwareRel;

            public uint SerialNumber;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
            public byte[] MezzanineSerNum;  // 4 x 8-char strings = 32 bytes

            public uint PCB_Revision;
            public uint ADC_NBits;
            public uint SAMCorrectionDataLoaded; // used only for x743 boards

            public int CommHandle;
            public int VMEHandle;

            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = MAX_LICENSE_LENGTH)]
            public string License;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_EventInfo_t
        {
            public uint EventSize;
            public uint BoardId;
            public uint Pattern;
            public uint ChannelMask;
            public uint EventCounter;
            public uint TriggerTimeTag;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_X742_GROUP_t
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_X742_CHANNEL_SIZE)]
            public uint[] ChSize; // the number of samples stored in DataChannel array

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_X742_CHANNEL_SIZE)]
            public IntPtr[] DataChannel; // array of pointers to float data

            public uint TriggerTimeTag;
            public ushort StartIndexCell;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_X743_GROUP_t
        {
            public uint ChSize; // the number of samples stored in DataChannel array

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_X743_CHANNELS_X_GROUP)]
            public IntPtr[] DataChannel; // array of pointers to float data

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_X743_CHANNELS_X_GROUP)]
            public ushort[] TriggerCount;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_X743_CHANNELS_X_GROUP)]
            public ushort[] TimeCount;

            public byte EventId;
            public ushort StartIndexCell;
            public ulong TDC;
            public float PosEdgeTimeStamp;
            public float NegEdgeTimeStamp;
            public ushort PeakIndex;
            public float Peak;
            public float Baseline;
            public float Charge;
        }

        // Dépendances nécessaires :
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public struct CAEN_String8
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 8)]
            public string Value;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_UINT16_EVENT_t
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_UINT16_CHANNEL_SIZE)]
            public uint[] ChSize; // the number of samples stored in DataChannel array  

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_UINT16_CHANNEL_SIZE)]
            public IntPtr[] DataChannel; // pointers to arrays of uint16_t
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_UINT8_EVENT_t
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_UINT8_CHANNEL_SIZE)]
            public uint[] ChSize; // the number of samples stored in DataChannel array  

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_UINT8_CHANNEL_SIZE)]
            public IntPtr[] DataChannel; // pointers to arrays of uint8_t
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_X742_EVENT_t
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_X742_GROUP_SIZE)]
            public byte[] GrPresent; // If the group has data the value is 1 otherwise is 0  

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_X742_GROUP_SIZE)]
            public CAEN_DGTZ_X742_GROUP_t[] DataGroup; // the array of ChSize samples
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_X743_EVENT_t
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_V1743_GROUP_SIZE)]
            public byte[] GrPresent; // If the group has data the value is 1 otherwise is 0  

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_V1743_GROUP_SIZE)]
            public CAEN_DGTZ_X743_GROUP_t[] DataGroup; // the array of ChSize samples
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_DPP_PHA_Event_t
        {
            public uint Format;
            public ulong TimeTag;
            public ushort Energy;
            public short Extras;
            public IntPtr Waveforms; // pointer to coded data inside the readout buffer
            public uint Extras2;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_DPP_PSD_Event_t
        {
            public uint Format;
            public uint Format2;
            public uint TimeTag;
            public short ChargeShort;
            public short ChargeLong;
            public short Baseline;
            public short Pur;
            public IntPtr Waveforms; // pointer to coded data inside the readout buffer
            public uint Extras;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_DPP_CI_Event_t
        {
            public uint Format;
            public uint TimeTag;
            public short Charge;
            public short Baseline;
            public IntPtr Waveforms;
        }

    
 
       [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_DPP_QDC_Event_t
        {
            public byte IsExtendedTimeStamp;
            public uint Format;
            public ulong TimeTag;
            public ushort Charge;
            public short Baseline;
            public ushort Pur;
            public ushort Overrange;
            public ushort SubChannel;
            public IntPtr Waveforms;  // Pointer to uint32_t[]
            public uint Extras;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_751_ZLE_Event_t
        {
            public uint timeTag;
            public uint baseline;
            public IntPtr Waveforms;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_730_ZLE_Waveforms_t
        {
            public uint TraceNumber;
            public IntPtr Trace;
            public IntPtr TraceIndex;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_730_ZLE_Channel_t
        {
            public uint fifo_full;
            public uint size_wrd;
            public uint baseline;
            public IntPtr DataPtr;
            public IntPtr Waveforms;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_730_ZLE_Event_t
        {
            public uint size;
            public ushort chmask;
            public uint tcounter;
            public ulong timeStamp;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_V1730_CHANNEL_SIZE)]
            public IntPtr[] Channel;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_730_DAW_Waveforms_t
        {
            public IntPtr Trace;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_730_DAW_Channel_t
        {
            public uint truncate;
            public uint EvType;
            public uint size;
            public ulong timeStamp;
            public ushort baseline;
            public IntPtr DataPtr;
            public IntPtr Waveforms;
        } // Waveform coincides with raw data for DAW, used for uniformity with other firmwares

        [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_730_DAW_Event_t
        {
            public uint size;
            public ushort chmask;
            public uint tcounter;
            public ulong timeStamp;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_V1730_CHANNEL_SIZE)]
            public IntPtr[] Channel;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_DPP_X743_Event_t
        {
            public float Charge; // in pico-Coulombs :  array of ChSize samples
            public int StartIndexCell;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_DPP_PHA_Waveforms_t
        {
            public uint Ns;
            public byte DualTrace;
            public byte VProbe1;
            public byte VProbe2;
            public byte VDProbe;
            public IntPtr Trace1;
            public IntPtr Trace2;
            public IntPtr DTrace1;
            public IntPtr DTrace2;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_DPP_PSD_Waveforms_t
        {
            public uint Ns;
            public byte dualTrace;
            public byte anlgProbe;
            public byte dgtProbe1;
            public byte dgtProbe2;

            public IntPtr Trace1;
            public IntPtr Trace2;
            public IntPtr DTrace1;
            public IntPtr DTrace2;
            public IntPtr DTrace3;
            public IntPtr DTrace4;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_751_ZLE_Waveforms_t
        {
            public uint Ns;
            public IntPtr Trace1;
            public IntPtr Discarded;
        }
        
        [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_DPP_QDC_Waveforms_t
        {
            public uint Ns;
            public byte dualTrace;
            public byte anlgProbe;
            public byte dgtProbe1;
            public byte dgtProbe2;

            public IntPtr Trace1;
            public IntPtr Trace2;
            public IntPtr DTrace1;
            public IntPtr DTrace2;
            public IntPtr DTrace3;
            public IntPtr DTrace4;
        }

        public const int CAEN_DGTZ_AutoAggregation = 0;

        /*!
         * \brief Defines the Pile Up Rejection method
         * \note Only for DPP-PSD and DPP-CI version 2
         */
        public enum CAEN_DGTZ_DPP_PUR_t
        {
            CAEN_DGTZ_DPP_PSD_PUR_DetectOnly, /*!< Only detect pile-up events by setting the Pur field in the readout data (CAEN_DGTZ_DPP_PSD_Event_t) */
            CAEN_DGTZ_DPP_PSD_PUR_Enabled /*!< Reject pile-up events. They won't be read out */
        }

        // CAEN_DGTZ_DPP_CI_PUR_DetectOnly and Enabled are same as PSD
        public enum CAEN_DGTZ_DPP_CI_PUR_t
        {
            CAEN_DGTZ_DPP_CI_PUR_DetectOnly = CAEN_DGTZ_DPP_PUR_t.CAEN_DGTZ_DPP_PSD_PUR_DetectOnly,
            CAEN_DGTZ_DPP_CI_PUR_Enabled = CAEN_DGTZ_DPP_PUR_t.CAEN_DGTZ_DPP_PSD_PUR_Enabled
        }

        public enum CAEN_DGTZ_DPP_Discrimination_t
        {
            CAEN_DGTZ_DPP_DISCR_MODE_LED, /*!< Leading Edge event discimination */
            CAEN_DGTZ_DPP_DISCR_MODE_CFD /*!< Constant Fraction event discrimination */
        }

        /*!
         * \brief Defines the trigger mode to be set with CAEN_DGTZ_SetDPPTriggerMode
         * \note Only for DPP-PSD and DPP-CI version 2
         */
        public enum CAEN_DGTZ_DPP_TriggerMode_t
        {
            CAEN_DGTZ_DPP_TriggerMode_Normal,
            CAEN_DGTZ_DPP_TriggerMode_Coincidence
        }

        /*!
         * \brief Defines the trigger configuration to be set with CAEN_DGTZ_SetDPPTriggerConfig
         * \note Only for DPP-PSD and DPP-CI version 2
         */
        public enum CAEN_DGTZ_DPP_TriggerConfig_t
        {
            CAEN_DGTZ_DPP_TriggerConfig_Peak,
            CAEN_DGTZ_DPP_TriggerConfig_Threshold
        }

        public enum CAEN_DGTZ_DPPFirmware_t
        {
            CAEN_DGTZ_DPPFirmware_PHA,
            CAEN_DGTZ_DPPFirmware_PSD,
            CAEN_DGTZ_DPPFirmware_CI,
            CAEN_DGTZ_DPPFirmware_ZLE,
            CAEN_DGTZ_DPPFirmware_QDC,
            CAEN_DGTZ_DPPFirmware_DAW,
            CAEN_DGTZ_NotDPPFirmware = -1
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_DPP_PHA_Params_t
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PHA_CHANNEL_SIZE)]
            public int[] M;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PHA_CHANNEL_SIZE)]
            public int[] m;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PHA_CHANNEL_SIZE)]
            public int[] k;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PHA_CHANNEL_SIZE)]
            public int[] ftd;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PHA_CHANNEL_SIZE)]
            public int[] a;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PHA_CHANNEL_SIZE)]
            public int[] b;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PHA_CHANNEL_SIZE)]
            public int[] thr;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PHA_CHANNEL_SIZE)]
            public int[] nsbl;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PHA_CHANNEL_SIZE)]
            public int[] nspk;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PHA_CHANNEL_SIZE)]
            public int[] pkho;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PHA_CHANNEL_SIZE)]
            public int[] blho;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PHA_CHANNEL_SIZE)]
            public int[] otrej;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PHA_CHANNEL_SIZE)]
            public int[] trgho;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PHA_CHANNEL_SIZE)]
            public int[] twwdt;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PHA_CHANNEL_SIZE)]
            public int[] trgwin;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PHA_CHANNEL_SIZE)]
            public int[] dgain;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PHA_CHANNEL_SIZE)]
            public float[] enf;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PHA_CHANNEL_SIZE)]
            public int[] decimation;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PHA_CHANNEL_SIZE)]
            public int[] enskim;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PHA_CHANNEL_SIZE)]
            public int[] eskimlld;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PHA_CHANNEL_SIZE)]
            public int[] eskimuld;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PHA_CHANNEL_SIZE)]
            public int[] blrclip;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PHA_CHANNEL_SIZE)]
            public int[] dcomp;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PHA_CHANNEL_SIZE)]
            public int[] trapbsl;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_DPP_PSD_Params_t
        {
            public int blthr;
            public int bltmo;
            public int trgho;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PSD_CHANNEL_SIZE)]
            public int[] thr;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PSD_CHANNEL_SIZE)]
            public int[] selft;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PSD_CHANNEL_SIZE)]
            public int[] csens;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PSD_CHANNEL_SIZE)]
            public int[] sgate;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PSD_CHANNEL_SIZE)]
            public int[] lgate;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PSD_CHANNEL_SIZE)]
            public int[] pgate;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PSD_CHANNEL_SIZE)]
            public int[] tvaw;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PSD_CHANNEL_SIZE)]
            public int[] nsbl;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PSD_CHANNEL_SIZE)]
            public int[] discr;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PSD_CHANNEL_SIZE)]
            public int[] cfdf;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PSD_CHANNEL_SIZE)]
            public int[] cfdd;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_PSD_CHANNEL_SIZE)]
            public CAEN_DGTZ_DPP_TriggerConfig_t[] trgc;

            public CAEN_DGTZ_DPP_PUR_t purh;
            public int purgap;
        }


        [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_DPP_CI_Params_t
        {
            public int purgap;
            public int purh;
            public int blthr;
            public int bltmo;
            public int trgho;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_CI_CHANNEL_SIZE)]
            public int[] thr;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_CI_CHANNEL_SIZE)]
            public int[] selft;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_CI_CHANNEL_SIZE)]
            public int[] csens;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_CI_CHANNEL_SIZE)]
            public int[] gate;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_CI_CHANNEL_SIZE)]
            public int[] pgate;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_CI_CHANNEL_SIZE)]
            public int[] tvaw;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_CI_CHANNEL_SIZE)]
            public int[] nsbl;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DPP_CI_CHANNEL_SIZE)]
            public CAEN_DGTZ_DPP_TriggerConfig_t[] trgc;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_751_ZLE_Params_t
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_ZLE_CHANNEL_SIZE)]
            public int[] NSampBck;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_ZLE_CHANNEL_SIZE)]
            public int[] NSampAhe;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_ZLE_CHANNEL_SIZE)]
            public int[] ZleUppThr;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_ZLE_CHANNEL_SIZE)]
            public int[] ZleUndThr;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_ZLE_CHANNEL_SIZE)]
            public int[] selNumSampBsl;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_ZLE_CHANNEL_SIZE)]
            public int[] bslThrshld;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_ZLE_CHANNEL_SIZE)]
            public int[] bslTimeOut;

            public int preTrgg;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_DPP_X743_Params_t
        {
            public CAEN_DGTZ_EnaDis_t disableSuppressBaseline;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_X743_CHANNELS_X_GROUP * MAX_V1743_GROUP_SIZE)]
            public uint[] startCell;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_X743_CHANNELS_X_GROUP * MAX_V1743_GROUP_SIZE)]
            public ushort[] chargeLength;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_X743_CHANNELS_X_GROUP * MAX_V1743_GROUP_SIZE)]
            public CAEN_DGTZ_EnaDis_t[] enableChargeThreshold;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_X743_CHANNELS_X_GROUP * MAX_V1743_GROUP_SIZE)]
            public float[] chargeThreshold;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_DPP_QDC_Params_t
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_X740_GROUP_SIZE)]
            public int[] trgho;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_X740_GROUP_SIZE)]
            public int[] GateWidth;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_X740_GROUP_SIZE)]
            public int[] PreGate;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_X740_GROUP_SIZE)]
            public int[] FixedBaseline;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_X740_GROUP_SIZE)]
            public int[] DisTrigHist;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_X740_GROUP_SIZE)]
            public int[] DisSelfTrigger;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_X740_GROUP_SIZE)]
            public int[] BaselineMode;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_X740_GROUP_SIZE)]
            public int[] TrgMode;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_X740_GROUP_SIZE)]
            public int[] ChargeSensitivity;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_X740_GROUP_SIZE)]
            public int[] PulsePol;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_X740_GROUP_SIZE)]
            public int[] EnChargePed;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_X740_GROUP_SIZE)]
            public int[] TestPulsesRate;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_X740_GROUP_SIZE)]
            public int[] EnTestPulses;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_X740_GROUP_SIZE)]
            public int[] InputSmoothing;

            public int EnableExtendedTimeStamp;
        }


        [StructLayout(LayoutKind.Sequential)]
        public struct CAEN_DGTZ_DRS4Correction_t
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_X742_CHANNEL_SIZE * 1024)]
            public short[] cell;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_X742_CHANNEL_SIZE * 1024)]
            public sbyte[] nsample;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024)]
            public float[] time;
        }

        public enum CAEN_DGTZ_SAM_CORRECTION_LEVEL_t
        {
            CAEN_DGTZ_SAM_CORRECTION_DISABLED = 0,
            CAEN_DGTZ_SAM_CORRECTION_PEDESTAL_ONLY = 1,
            CAEN_DGTZ_SAM_CORRECTION_INL = 2,
            CAEN_DGTZ_SAM_CORRECTION_ALL = 3,
        }


    }
}
