using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using static HyperGamma.Classes.CAENDigitizerType;

namespace HyperGamma.Classes
{
    internal class CAENDigitizer
    {
        /* ****************************************************************************
        * 
        * CAEN SpA - Computing Division
        * Via Vetraia, 11 - 55049 - Viareggio ITALY
        * +390594388398 - www.caen.it
        *
        ***************************************************************************
        *  
        * CAENDigitizer.cs
        * CAEN - Digitizer Library (C# Translation)
        * Based on original C header CAENDigitizer.h
        * 
        * Translated by Christian Doimo
        * 
        ***************************************************************************/
        public static string _CAEN_DGTZ_STR_HELPER(string S) => S;
        public static string CAEN_DGTZ_STR(string S) => _CAEN_DGTZ_STR_HELPER(S);

        public const int CAEN_DGTZ_VERSION_MAJOR = 2;       //!< Major version
        public const int CAEN_DGTZ_VERSION_MINOR = 17;      //!< Minor version
        public const int CAEN_DGTZ_VERSION_PATCH = 3;       //!< Patch version

        public static readonly string CAEN_DGTZ_VERSION =
            CAEN_DGTZ_STR(CAEN_DGTZ_VERSION_MAJOR.ToString()) + "." +
            CAEN_DGTZ_STR(CAEN_DGTZ_VERSION_MINOR.ToString()) + "." +
            CAEN_DGTZ_STR(CAEN_DGTZ_VERSION_PATCH.ToString());
        //!< The version string as Major.Minor.Patch

        public static readonly int CAEN_DGTZ_VERSION_NUMBER =
            CAEN_DGTZ_VERSION_MAJOR * 10000 +
            CAEN_DGTZ_VERSION_MINOR * 100 +
            CAEN_DGTZ_VERSION_PATCH;
        //!< The version number: for example version 1.2.3 gives 10203

        public const int MAX_PROBENAMES_LEN = 50;

        private const string DLL_NAME = "C:\\Users\\Gamma_MRI\\Desktop\\CAEN\\CAENDPP-QDC_Demo\\bin\\CAENDigitizer.dll";

        // DEPRECATED function attribute simulation (C# does not support macros)
        // You can use [Obsolete] for marking deprecated methods in C#
        // Example: [Obsolete("This function is deprecated")]

        /**************************************************************************//**
        * \brief   Returns the Software Release of the library
        *
        * \param   [OUT] SwRel: the Software Release of the library.
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_SWRelease(IntPtr SwRel);

        /**************************************************************************//**
        * \brief   Opens the Digitizer
        *
        * \param   [IN]  LinkType      : The link used by the device
        * \param   [IN]  LinkNum:
        *                         - when using CONET, it is the optical link number to be used
        *                         - when using USB, it is the USB device number to be used
        * \param   [IN]  ConetNode     :
        *                         - for CONET identify  which device in the daisy-chain is addressed
        *                         - for USB must be 0.
        * \param   [IN]     VMEBaseAddress: The VME base address of the board in case you want to access a board through VME bus, 0 otherwise.                         
        * \param   [OUT] handle        : device handler
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_OpenDigitizer(
            CAEN_DGTZ_ConnectionType LinkType,
            int LinkNum,
            int ConetNode,
            uint VMEBaseAddress,
            out int handle);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_OpenDigitizer2(
            CAEN_DGTZ_ConnectionType LinkType,
            IntPtr arg,
            int ConetNode,
            uint VMEBaseAddress,
            out int handle);

        /**************************************************************************//**
        * \brief     Closes the Digitizer
        *
        * \param     [IN] handle: digitizer handle to be closed
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_CloseDigitizer(int handle);

        /**************************************************************************//**
        * \brief     Writes a 32-bit word in a specific address offset of the digitizer
        *
        * \param     [IN] handle  : the digitizer handle
        * \param    [IN] Address : the register address offset
        * \param    [IN] Data    : the 32-bit data to write
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_WriteRegister(int handle, uint Address, uint Data);

        /**************************************************************************//**
        * \brief     Reads a 32-bit word from a specific address offset of the digitizer
        *
        * \param     [IN] handle  : the digitizer handle
        * \param    [IN] Address : the register address offset
        * \param    [IN] Data    : the 32-bit data read from the digitizer
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_ReadRegister(int handle, uint Address, out uint Data);

        /**************************************************************************//**
        * \brief     Retrieves the board information of the digitizer
        *
        * \param     [IN] handle     : the digitizer handle
        * \param    [OUT] BoardInfo : the CAEN_DGTZ_BoardInfo_t with the board information retrieved from the device
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_GetInfo(int handle, out CAEN_DGTZ_BoardInfo_t BoardInfo);

        /**************************************************************************//**
        * \brief     Resets the Digitizer. All internal registers and states are restored
        *           to defaults.
        *
        * \param     [IN] handle: digitizer handle to be reset
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_Reset(int handle);

        /**************************************************************************//**
        * \brief     Clears the data stored in the buffers of the Digitizer
        *
        * \param     [IN] handle: digitizer handle.
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_ClearData(int handle);

        /**************************************************************************//**
        * \brief     Sends a Software trigger to the Digitizer
        *
        * \param     [IN] handle: digitizer handle.
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_SendSWtrigger(int handle);

        /**************************************************************************//**
        * \brief     Starts Digitizers acquisition.
        *
        * \param     [IN] handle: digitizer handle.
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_SWStartAcquisition(int handle);

        /**************************************************************************//**
        * \brief     Stops Digitizer acquisition 
        *
        * \param     [IN] handle: digitizer handle.
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_SWStopAcquisition(int handle);

        /**************************************************************************//**
        * \brief     Enable/disable Interrupts and set the Interrupt level used by the Digitizer
        *
        * \param     [IN] handle       : digitizer handle.
        * \param     [IN] state        : interrupts enable status
        * \param     [IN] level        : VME IRQ Level 
        * \param     [IN] status_id    : VME status_id to assign to the Digitizer
        * \param     [IN] event_number : number of event required to raise interrupt
        * \param     [IN] mode         : interrupt mode [CAEN_DGTZ_IRQ_MODE_RORA|CAEN_DGTZ_IRQ_MODE_ROAK]
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_SetInterruptConfig(int handle, CAEN_DGTZ_EnaDis_t state, byte level, uint status_id, ushort event_number, CAEN_DGTZ_IRQMode_t mode);

        /**************************************************************************//**
        * \brief     Gets current Interrupt settings of the Digitizer
        *
        * \param     [IN] handle       : digitizer handle.
        * \param     [OUT] state       : interrupts state [CAEN_DGTZ_ENABLE|CAEN_DGTZ_DISABLE]
        * \param     [OUT] level       : current VME IRQ Level of the Digitizer
        * \param     [OUT] status_id   : current VME status_id of the the Digitizer
        * \param     [OUT] event_number: number of event required to raise an interrupt
        * \param     [OUT] mode        : interrupt mode [CAEN_DGTZ_IRQ_MODE_RORA|CAEN_DGTZ_IRQ_MODE_ROAK]
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_GetInterruptConfig(int handle, out CAEN_DGTZ_EnaDis_t state, out byte level, out uint status_id, out ushort event_number, out CAEN_DGTZ_IRQMode_t mode);

        /**************************************************************************//**
        * \brief     Waits for an interrupt by the Digitizer
        *
        * \param     [IN] handle  : digitizer handle
        * \param     [IN] timeout : timeout (in milliseconds)
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_IRQWait(int handle, uint timeout);

        /**************************************************************************//**
        * \brief     Waits for an interrupt from a CAEN VME Bridge
        *
        * \param   [IN]  LinkType  : The link used to connect to the CAEN VME Bridge 
        * \param   [IN]  LinkNum   :
        *                            - when using CONET, it is the optical link number to be used
        *                            - when using USB, it is the USB device number to be used
        * \param   [IN]  ConetNode :
        *                            - for CONET identify  witch device in the daisy-chain is addressed
        *                            - for USB must be 0.
        * \param   [IN]  IRQMask   : A bit-mask indicating the IRQ lines
        * \param   [IN]     timeout   : timeout (in milliseconds)                         
        * \param   [OUT] VMEHandle : device handler of the CAEN VME Bridge that received interrupt request
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_VMEIRQWait(CAEN_DGTZ_ConnectionType LinkType, int LinkNum, int ConetNode, byte IRQMask, uint timeout, out int VMEHandle);

        /**************************************************************************//**
        * \brief     Checks VME interrupt level
        *
        * \param   [IN] VMEhandle : handle of CAEN VME Bridge that raised the interrupt request (retrieved from CAEN_DGTZ_VMEIRQWait function)
        * \param   [OUT] Mask     : bitmask representing the active VME interrupt requests. 
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_VMEIRQCheck(int VMEHandle, out byte Mask);

        /**************************************************************************//**
        * \brief     Performs a VME Interrupt Acknowledge cycle to know the board_id of the board that raised an interrupt
        *
        * \param   [IN] handle     : handle of the CAEN VME Bridge that raised the interrupt (retrieved from CAEN_DGTZ_VMEIRQWait function)
        * \param   [IN] level      : VME interrupt level to acknowledge 
        * \param   [OUT] board_id  : VME Digitizer board id of the interrupter
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_VMEIACKCycle(int VMEHandle, byte level, out int board_id);

        /**************************************************************************//**
        * \brief     Sets Dual Edge Sampling (DES) mode. Valid only for digitizers that supports this acquisiton mode
        *
        * \param     [IN] handle : digitizer handle
        * \param     [IN] enable : Enable/Disable Dual Edge Sampling mode
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_SetDESMode(int handle, CAEN_DGTZ_EnaDis_t enable);

        /**************************************************************************//**
        * \brief     Gets Dual Edge Sampling (DES) mode. Valid only for digitizers that supports this acquisiton mode.
        *
        * \param     [IN] handle  : digitizer handle
        * \param     [OUT] enable : shows current DES mode status (enabled/disabled)
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_GetDESMode(int handle, out CAEN_DGTZ_EnaDis_t enable);


        /**************************************************************************//**
        * \brief     Sets acquisition record length
        *
        * \param     [IN] handle  : digitizer handle
        * \param     [IN] size    : the size of the record (in samples)
        * \param    [IN] channel : \c int specifying the channel to set the record length for. 
        *                           DPP-PSD and DPP-CI require this parameter,
        *                           DPP-PHA ignores it
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_SetRecordLength(int handle, uint size, int channel);


        /**************************************************************************//**
        * \brief     Gets current acquisition record length
        *
        * \param     [IN] handle  : digitizer handle
        * \param     [OUT] size   : the size of the record (in samples)
        * \param    [IN] channel : \c int specifying the channel to get the record length for. 
        *                           DPP-PSD and DPP-CI require this parameter,
        *                           DPP-PHA ignores it
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_GetRecordLength(int handle, out uint size, int channel);


        /**************************************************************************//**
        * \brief     Sets channels that will be  enabled into events
        *
        * \param     [IN] handle : digitizer handle.
        * \param     [IN] mask   : enabled channels mask.
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_SetChannelEnableMask(int handle, uint mask);


        /**************************************************************************//**
        * \brief     Gets current mask of enabled channels in events.
        *           If a mask bit is set, corresponding channel is currenly enabled for event readout
        *
        * \param     [IN] handle : digitizer handle.
        * \param     [OUT] mask  : enabled channels mask.
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_GetChannelEnableMask(int handle, out uint mask);


        /**************************************************************************//**
        * \brief     Sets channels group that will be enabled into events. 
        *
        *           Valid only for digitizers that supports channel groups (V1740, DT5740 for instance).
        *           Please refer to digitizers documentation.
        * \param     [IN] handle : digitizer handle.
        * \param     [IN] mask   : channels group mask.
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_SetGroupEnableMask(int handle, uint mask);


        /**************************************************************************//**
        * \brief     Gets current mask of enabled channel groups in events. 
        *           Valid only for digitizers that supports channel groups (V1740, DT5740 for instance).
        *
        * \param     [IN] handle : digitizer handle.
        * \param     [OUT] mask  : current channels group mask.
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_GetGroupEnableMask(int handle, out uint mask);


        /**************************************************************************//**
        * \brief     Sets oneof the available trigger mode
        *
        * \param     [IN] handle : digitizer handle
        * \param     [IN] mode   : trigger mode
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_SetSWTriggerMode(int handle, CAEN_DGTZ_TriggerMode_t mode);

        /**************************************************************************//**
        * \brief     Sets external trigger input mode
        *
        * \param     [IN] handle : digitizer handle.
        * \param     [IN] mode   : external trigger input mode.
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_SetExtTriggerInputMode(int handle, CAEN_DGTZ_TriggerMode_t mode);

        /**************************************************************************//**
        * \brief     Gets current external trigger input mode
        *
        * \param     [IN] handle : digitizer handle.
        * \param     [OUT] mode  : extrnal input trigger mode.
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_GetExtTriggerInputMode(int handle, out CAEN_DGTZ_TriggerMode_t mode);

        /**************************************************************************//**
        * \brief     Sets software trigger mode
        *
        * \param     [IN] handle : digitizer handle
        * \param     [OUT] mode  : trigger mode
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_GetSWTriggerMode(int handle, out CAEN_DGTZ_TriggerMode_t mode);

        /**************************************************************************//**
        * \brief     Sets channel self trigger mode according to CAEN_DGTZ_TriggerMode_t. 
        *
        * \param     [IN] handle      : digitizer handle
        * \param     [IN] mode        : self trigger mode
        * \param    [IN] channelmask : channel mask to select affected channels.
        * \return  0 = Success; negative numbers are error codes
        *
        * NOTE: since x730 board family has even and odd channels paired, the user
        *  shouldn't call this function separately for the channels of the same pair,
        *  otherwise the second call will overwrite the setting of the first one. The
        *  user should instead call at maximum once for every pair with the relevant
        *  bits of the channelmask already set to the correct value.
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_SetChannelSelfTrigger(int handle, CAEN_DGTZ_TriggerMode_t mode, uint channelmask);

        /**************************************************************************//**
        * \brief     Gets current channel self trigger mode setting. 
        *
        * \param     [IN] handle  : digitizer handle
        * \param    [IN] channel : select channel to get the self trigger mode
        * \param     [OUT] mode   : current trigger mode for selected channel
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_GetChannelSelfTrigger(int handle, uint channel, out CAEN_DGTZ_TriggerMode_t mode);

        /**************************************************************************//**
        * \brief     Sets channel group self trigger mode according to mode 
        *           Valid only for digitizers that supports channel groups (V1740, DT5740 for instance).
        *
        * \param     [IN] handle    : digitizer handle
        * \param     [IN] mode      : trigger mode to set for selected channel groups
        * \param    [IN] groupmask : channel group selection mask
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_SetGroupSelfTrigger(int handle, CAEN_DGTZ_TriggerMode_t mode, uint groupmask);

        /**************************************************************************//**
        * \brief     Gets channel group self trigger mode.
        *           Valid only for digitizers that supports channel groups (V1740, DT5740 for instance).
        *
        * \param     [IN] handle : digitizer handle
        * \param    [IN] group  : the group of channels to get the trigger information
        * \param     [OUT] mode  : the mode of the trigger
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_GetGroupSelfTrigger(int handle, uint group, out CAEN_DGTZ_TriggerMode_t mode);

        /**************************************************************************//**
        * \brief     Selects which channel is enabled to contribute to event among available channels of selected channel group. 
        *           Valid only for digitizers that supports channel groups (V1740, DT5740 for instance).
        *
        * \param     [IN] handle      : digitizer handle.
        * \param     [IN] group       : channel group.
        * \param     [IN] channelmask : mask of channels to enable in event readout
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_SetChannelGroupMask(int handle, uint group, uint channelmask);

        /// <summary>
        /// Gets current channel that are enabled to contribute to event among available channels of selected channel group.
        /// Valid only for digitizers that supports channel groups (V1740, DT5740 for instance).
        /// </summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_GetChannelGroupMask(int handle, uint group, out uint channelmask);

        /// <summary>
        /// Sets post trigger for next acquisitions
        /// </summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_SetPostTriggerSize(int handle, uint percent);

        /// <summary>
        /// Gets current post trigger length
        /// </summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_GetPostTriggerSize(int handle, out uint percent);

        /// <summary>
        /// Sets the pre-trigger size, which is the portion of acquisition window visible before a trigger
        /// Note: This function is only available to DPP enabled firmwares and only to DPP-PHA, DPP-PSD and DPP-CI
        /// </summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_SetDPPPreTriggerSize(int handle, int ch, uint samples);

        /// <summary>
        /// Gets the pre-trigger size
        /// </summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_GetDPPPreTriggerSize(int handle, int ch, out uint samples);

        /// <summary>
        /// Sets the DC offset for a specified channel
        /// </summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_SetChannelDCOffset(int handle, uint channel, uint Tvalue);

        /// <summary>
        /// Gets the DC offset for a specified channel
        /// </summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_GetChannelDCOffset(int handle, uint channel, out uint Tvalue);

        /// <summary>
        /// Sets the DC offset for a specified group of channels
        /// </summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_SetGroupDCOffset(int handle, uint group, uint Tvalue);

        /// <summary>
        /// Gets the DC offset from a specified group of channels
        /// </summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_GetGroupDCOffset(int handle, uint group, out uint Tvalue);

        /// <summary>
        /// Sets the Trigger Threshold for a specific channel
        /// </summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_SetChannelTriggerThreshold(int handle, uint channel, uint Tvalue);

        /// <summary>
        /// Gets current Trigger Threshold from a specified channel
        /// </summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_GetChannelTriggerThreshold(int handle, uint channel, out uint Tvalue);

        /// <summary>
        /// Set the pulse polarity for the specified channel
        /// </summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_SetChannelPulsePolarity(int handle, uint channel, CAEN_DGTZ_PulsePolarity_t pol);

        /// <summary>
        /// Get the value of the pulse polarity for the specified channel
        /// </summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_GetChannelPulsePolarity(int handle, uint channel, out CAEN_DGTZ_PulsePolarity_t pol);

        /// <summary>
        /// Sets the Trigger Threshold for a specified group of channels
        /// </summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CAEN_DGTZ_SetGroupTriggerThreshold(int handle, uint group, uint Tvalue);

        /// <summary>
        /// Gets the Trigger Threshold from a specified group of channels.
        /// </summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_GetGroupTriggerThreshold(int handle, uint group, out uint Tvalue);

        /// <summary>
        /// Sets Zero Suppression mode.
        /// </summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_SetZeroSuppressionMode(int handle, CAEN_DGTZ_ZS_Mode_t mode);

        /// <summary>
        /// Gets current Zero Suppression mode.
        /// </summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_GetZeroSuppressionMode(int handle, out CAEN_DGTZ_ZS_Mode_t mode);

        /// <summary>
        /// Sets Zero Suppression parameters for a specific channel.
        /// </summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_SetChannelZSParams(int handle, uint channel, CAEN_DGTZ_ThresholdWeight_t weight, int threshold, int nsamp);

        /// <summary>
        /// Gets current Zero Suppression parameters from a specified channel.
        /// </summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_GetChannelZSParams(int handle, uint channel, out CAEN_DGTZ_ThresholdWeight_t weight, out int threshold, out int nsamp);

        /// <summary>
        /// Sets digitizer acquisition mode.
        /// </summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_SetAcquisitionMode(int handle, CAEN_DGTZ_AcqMode_t mode);

        /// <summary>
        /// Gets the acquisition mode of the digitizer.
        /// </summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_GetAcquisitionMode(int handle, out CAEN_DGTZ_AcqMode_t mode);

        /// <summary>
        /// Sets the run synchronization mode of the digitizer.
        /// </summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_SetRunSynchronizationMode(int handle, CAEN_DGTZ_RunSyncMode_t mode);

        /// <summary>
        /// Gets the run synchronization mode of the digitizer.
        /// </summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_GetRunSynchronizationMode(int handle, out CAEN_DGTZ_RunSyncMode_t mode);

        /// <summary>
        /// Sets waveform to output on Digitizer Analog Monitor Front Panel output.
        /// </summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_SetAnalogMonOutput(int handle, CAEN_DGTZ_AnalogMonitorOutputMode_t mode);

        /// <summary>
        /// Gets current waveform selected to drive Digitizer Analog Monitor Front Panel output.
        /// </summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_GetAnalogMonOutput(int handle, out CAEN_DGTZ_AnalogMonitorOutputMode_t mode);

        /// <summary>
        /// Sets the Analog Inspection Monitor parameters for a digitizer.
        /// </summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_SetAnalogInspectionMonParams(int handle, uint channelmask, uint offset, CAEN_DGTZ_AnalogMonitorMagnify_t mf, CAEN_DGTZ_AnalogMonitorInspectorInverter_t ami);

        /// <summary>
        /// Gets Analog Inspection Monitor parameters from a digitizer.
        /// </summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_GetAnalogInspectionMonParams(int handle, out uint channelmask, out uint offset, out CAEN_DGTZ_AnalogMonitorMagnify_t mf, out CAEN_DGTZ_AnalogMonitorInspectorInverter_t ami);

        /// <summary>
        /// Disables BERR as transfer termination signal from slave (digitizer).
        /// </summary>
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_DisableEventAlignedReadout(int handle);

        /****************************************************************************
        * \brief     Enable or disable the Pack 2.5 mode of V1720/DT5720 Digitizers
        *
        * \param     [IN] handle : digitizer handle
        * \param     [IN] mode: Enable/Disable the Pack 2,5 mode 
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_SetEventPackaging(int handle, CAEN_DGTZ_EnaDis_t mode);



        /****************************************************************************
        * \brief     get the information about the Pack 2.5 mode of V1720/DT5720 Digitizers
        *
        * \param     [IN] handle : digitizer handle
        * \param     [OUT] mode: Enable/Disable the Pack 2,5 mode 
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_GetEventPackaging(int handle, out CAEN_DGTZ_EnaDis_t mode);


        /****************************************************************************
        * \brief     Sets max aggregate number for each transfer
        * \On DPP-PHA, DPP-PSD and DPP-CI you can use CAEN_DGTZ_SetDPPEventAggregation
        *
        * \param     [IN] handle    : digitizer handle
        * \param     [IN] numAggr : Maximum Event Number for transfer
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_SetMaxNumAggregatesBLT(int handle, uint numAggr);


        /****************************************************************************
        * \brief     Sets max event number for each transfer
        * \deprecated On DPP-PHA, DPP-PSD and DPP-CI use CAEN_DGTZ_SetDPPEventAggregation
        *
        * \param     [IN] handle    : digitizer handle
        * \param     [IN] numEvents : Maximum Event Number for transfer
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_SetMaxNumEventsBLT(int handle, uint numEvents);


        /****************************************************************************
        * \brief     Gets the max number of aggregates of each block transfer  
        *
        * \param     [IN]  handle    : digitizer handle
        * \param     [OUT] numEvents : the number of aggregates set.
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_GetMaxNumAggregatesBLT(int handle, out uint numAggr);


        /****************************************************************************
        * \brief     Gets the max number of events of each block transfer
        * \deprecated On DPP-PHA, DPP-PSD and DPP-CI use CAEN_DGTZ_SetDPPEventAggregation         
        *
        * \param     [IN]  handle    : digitizer handle
        * \param     [OUT] numEvents : the number of events set.
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_GetMaxNumEventsBLT(int handle, out uint numEvents);


        /****************************************************************************
        * \brief     Allocates memory buffer to hold data received from digitizer.
        * \note     Grandfathered into the <b>new readout API</b>
        *
        * \param     [IN]  handle : digitizer handle
        * \param     [OUT] buffer : the address of the buffer pointer (WARNING: the *buffer MUST be initialized to NULL)
        * \param     [OUT] size   : the size in byte of the buffer allocated
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_MallocReadoutBuffer(int handle, out IntPtr buffer, out uint size);


        /****************************************************************************
        * \brief     Reads data (events) from the digitizer.
        * \note        Grandfathered into the <b>new readout API</b>
        *
        * \param     [IN]  handle     : digitizer handle
        * \param     [OUT] buffer     : address of the buffer that will store data (acquisition buffer)
        * \param     [OUT] bufferSize : the size of the data stored in the buffer
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_ReadData(int handle, CAEN_DGTZ_ReadMode_t mode, IntPtr buffer, ref uint bufferSize);


        /****************************************************************************
        * \brief     Frees memory allocated by the CAEN_DGTZ_MallocReadoutBuffer.
        * \note     Grandfathered into the <b>new readout API</b>
        *
        * \param     [IN] handle : digitizer handle
        * \param     [IN] buffer : address to the acquisition buffer returned by CAEN_DGTZ_MallocReadoutBuffer
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_FreeReadoutBuffer(out IntPtr buffer);


        /****************************************************************************
        * \brief     Gets current number of event stored in the acquisition buffer.
        * \deprecated On DPP-PHA, DPP-PSD and DPP-CI use the <b>new readout API</b>
        *
        * \param     [IN] handle     : digitizer handle
        * \param     [IN] buffer     : Address to the acquisition buffer 
        * \param     [IN] bufferSize : Size of the data stored in the acquisition buffer
        * \param     [OUT] numEvents : Number of events stored in the acquisition buffer
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_GetNumEvents(int handle, IntPtr buffer, uint buffsize, out uint numEvents);


        /****************************************************************************
        * \brief     Retrieves the information associated with a specified event
        * \deprecated On DPP-PHA, DPP-PSD and DPP-CI use the <b>new readout API</b>
        *
        * \param     [IN] handle     : digitizer handle
        * \param     [IN] buffer     : Address of the acquisition buffer 
        * \param     [IN] bufferSize : acquisition buffer size (in samples)
        * \param     [IN] numEvents  : Number of events stored in the acquisition buffer
        * \param     [OUT] eventInfo : Event Info structure containing the information about the specified event
        * \param     [OUT] EventPtr  : Pointer to the requested event in the acquisition buffer
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_GetEventInfo(int handle, IntPtr buffer, uint buffsize, int numEvent, out CAEN_DGTZ_EventInfo_t eventInfo, out IntPtr EventPtr);


        /****************************************************************************
        * \brief     Decodes a specified event stored in the acquisition buffer
        * \deprecated On DPP-PHA, DPP-PSD and DPP-CI use the <b>new readout API</b>
        *
        * \param     [IN]  handle   : digitizer handle
        * \param     [IN]  EventPtr : pointer to the requested event in the acquisition buffer
        * \param     [OUT] Evt      : event structure with the requested event data
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_DecodeEvent(int handle, IntPtr evtPtr, out IntPtr Evt);


        /****************************************************************************
        * \brief     Releases the event returned by the CAEN_DGTZ_DecodeEvent
        * \deprecated On DPP-PHA, DPP-PSD and DPP-CI use the <b>new readout API</b>
        *
        * \param     [IN] handle : digitizer handle
        * \param     [IN] Evt    : event structure that store the decoded event.
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_FreeEvent(int handle, out IntPtr Evt);


        /****************************************************************************
        * \brief     Decodes and returns all the DPP events stored in the acquisition buffers.
        * \note     Part of the <b>new readout API</b>
        *
        * \param    [IN]  handle     : digitizer handle
        * \param     [IN]  buffer     : address of the acquisition buffer
        * \param     [IN]  buffsize   : acquisition buffer size (in samples)
        * \param     [OUT] events     : pointer to the event list (allocated via MallocDPPEvents)
        * \param    [OUT] numEventsArray  : pointer to an array of int which will contain the number of events found per channel
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_GetDPPEvents(int handle, IntPtr buffer, uint buffsize, [In, Out] IntPtr[] events, [In, Out] uint[] numEvents);

        /****************************************************************************
        * \brief     Allocates the event buffer matrix which is handled by CAEN_DGTZ_GetDPPEvents.
        *           The matrix has one event array per channel and must be declared as a MAX_CH-sized array of pointers.
        * \note     Part of the <b>new readout API</b>
        *
        * \param     [IN]  handle         : digitizer handle
        * \param     [OUT] events         : pointer to the event matrix, which shall be of type:
        *                                   - CAEN_DGTZ_DPP_PHA_Event_t, for DPP-PHA,
        *                                   - CAEN_DGTZ_DPP_PSD_Event_t, for DPP-PSD
        *                                   - CAEN_DGTZ_DPP_CI_Event_t, for DPP-CI
        * \param    [OUT] allocatedSize  : size in bytes of the event list
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_MallocDPPEvents(int handle, [Out] IntPtr[] events, out uint allocatedSize);


        /****************************************************************************
        * \brief     Deallocates the event buffer matrix.
        * \note     Part of the <b>new readout API</b>
        *
        * \param     [IN]  handle  : digitizer handle
        * \param     [IN] events   : pointer to the event buffer
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_FreeDPPEvents(int handle, out IntPtr events);


        /****************************************************************************
        * \brief     Allocates the waveform buffer, which is used by CAEN_DGTZ_DecodeDPPWaveforms.
        * \note     Part of the <b>new readout API</b>
        *
        * \param     [IN]  handle         : digitizer handle
        * \param     [OUT] waveforms      : pointer to the waveform buffer, which shall be of type:
        *                                  - CAEN_DGTZ_DPP_PHA_Waveforms_t, for DPP-PHA
        *                                   - CAEN_DGTZ_DPP_PSD_Waveforms_t, for DPP-PSD
        *                                   - CAEN_DGTZ_DPP_CI_Waveforms_t, for DPP-CI
        * \param    [OUT] allocatedSize  : size in bytes of the waveform buffer
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_MallocDPPWaveforms(int handle, out IntPtr waveforms, out uint allocatedSize);


        /****************************************************************************
        * \brief     Deallocates the waveform buffer.
        * \note     Part of the <b>new readout API</b>
        *
        * \param [IN] handle     : digitizer handle
        * \param [IN] waveforms  : pointer to the waveform buffer
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_FreeDPPWaveforms(int handle, IntPtr Waveforms);


        /****************************************************************************
        * \brief     Decodes the waveforms contained inside an event.
        * \note     Part of the <b>new readout API</b>
        *
        * \param [IN] handle     : digitizer handle
        * \param [IN] events     : pointer to the event
        * \param [OUT] waveforms : pointer to the (preallocated) waveform list
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_DecodeDPPWaveforms(int handle, IntPtr eventPtr, IntPtr waveformsPtr);


        /****************************************************************************
        * \brief     Sets the number of events that each aggregate will contain
        *
        * \param [IN] handle      : digitizer handle
        * \param [IN] numEvents   : number of events per aggregate
        * \param [IN] channel     : optional parameter in the form of an int to specify the channel
                                       (required for DPP-PSD and DPP-CI, ignored by DPP-PHA)
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_SetNumEventsPerAggregate(int handle, uint numEvents);


        /****************************************************************************
        * \brief     Gets the number of events that each aggregate will contain 
        * \deprecated 
        *
        * \param     [IN] handle      : digitizer handle
        * \param     [OUT] numEvents  : number of events per aggregate
        * \param     [IN] channel     : optional parameter in the form of an int to specify the channel
                                       (required for DPP-PSD and DPP-CI, ignored by DPP-PHA)
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_GetNumEventsPerAggregate(int handle, out uint numEvents);


        /****************************************************************************
        * \brief     Set event aggregation parameters
        * \note     Only for DPP-PHA, DPP-PSD and DPP-CI
        *
        * \param     [IN] handle      : digitizer handle
        * \param     [IN] threshold   : Specifies how many events to let accumulate in the board memory before they are rendered available for readout. 
        *                              A low number maximizes responsiveness, since data are read as soon as they are stored in memory, while a high number maximizes efficiency, since fewer transfers are made.
        *                              Supplying 0 will let the library choose the best value depending on acquisition mode and other parameters.
        * \param     [IN] maxsize     : Specifies the maximum size in bytes of the event buffer on the PC side.
        *                              This parameter might be useful in case the computer has very low RAM. 
        *                              Normally, though, it is safe to supply 0 as this parameter, so that the library will choose an appropriate value automatically.
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_SetDPPEventAggregation(int handle, int threshold, int maxsize);


        /****************************************************************************
        * \brief     Set DPP configuration parameters for DPP-PHA, DPP-PSD or DPP-CI
        * \note     Only for DPP-PHA, DPP-PSD and DPP-CI
        *
        * \param     [IN] handle      : digitizer handle
        * \param     [IN] channelMask : A bit mask indicating the channels to apply the DPP parameters  (not used with x743 family)
        * \param     [IN] params      : Pointer to a preallocated struct of type:
        *                               - CAEN_DGTZ_DPP_PHA_Params_t, in case of DPP-PHA
        *                               - CAEN_DGTZ_DPP_PSD_Params_t,  in case of DPP-PSD
        *                               - CAEN_DGTZ_DPP_CI_Params_t, in case of DPP-CI
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_SetDPPParameters(int handle, uint channelMask, IntPtr paramsPtr);


        /****************************************************************************
        * \brief     Set the DPP acquisition mode.
        *
        * \param     [IN] handle : digitizer handle
        * \param     [IN] mode: The DPP acquisition mode
        * \param     [IN] param: The acquisition data to retrieve in acquisition
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_SetDPPAcquisitionMode(int handle, CAEN_DGTZ_DPP_AcqMode_t mode, CAEN_DGTZ_DPP_SaveParam_t param);


        /****************************************************************************
        * \brief     Get the information about the DPP acquisition mode.
        *
        * \param     [IN] handle : digitizer handle
        * \param     [OUT] mode: The DPP acquisition mode
        * \param     [OUT] param: The acquisition data to retrieve in acquisition
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_GetDPPAcquisitionMode(int handle, out CAEN_DGTZ_DPP_AcqMode_t mode, out CAEN_DGTZ_DPP_SaveParam_t param);


        /****************************************************************************
        * \brief     Sets the DPP Trigger mode (DPP-PSD and DPP-CI only)
        *
        * \param     [IN] handle : digitizer handle
        * \param     [IN] mode:   the desired trigger mode:
        *                         - CAEN_DGTZ_DPP_TriggerMode_Normal
        *                          - CAEN_DGTZ_DPP_TriggerMode_Coincidence
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_SetDPPTriggerMode(int handle, CAEN_DGTZ_DPP_TriggerMode_t mode);


        /****************************************************************************
        * \brief     Gets the current DPP Trigger mode (DPP-PSD and DPP-CI only)
        *
        * \param     [IN] handle : digitizer handle
        * \param     [OUT] mode:   the current trigger mode
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_GetDPPTriggerMode(int handle, out CAEN_DGTZ_DPP_TriggerMode_t mode);


        /****************************************************************************
        * \brief     Set the information about the output signal of the DPP-PHA acquisition mode.
        *
        * \param     [IN] handle : digitizer handle
        * \param     [IN] mode: The Virtual Probe mode
        * \param     [IN] vp1: The Virtual Probe1 mode
        * \param     [IN] vp2: The Virtual Probe2 mode
        * \param     [IN] dp: The Digital Probe mode
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        [Obsolete("Deprecated in DPP firmware")]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_SetDPP_PHA_VirtualProbe(int handle, CAEN_DGTZ_DPP_VirtualProbe_t mode, CAEN_DGTZ_DPP_PHA_VirtualProbe1_t vp1, CAEN_DGTZ_DPP_PHA_VirtualProbe2_t vp2, CAEN_DGTZ_DPP_PHA_DigitalProbe_t dp);


        /****************************************************************************
        * \brief     Get the information about the output signal of the DPP-PHA acquisition mode.
        *
        * \param     [IN] handle : digitizer handle
        * \param     [OUT] mode: The Virtual Probe mode
        * \param     [OUT] vp1: The Virtual Probe1 mode
        * \param     [OUT] vp2: The Virtual Probe2 mode
        * \param     [OUT] dp: The Digital Probe mode
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        [Obsolete("Deprecated in DPP firmware")]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_GetDPP_PHA_VirtualProbe(int handle, out CAEN_DGTZ_DPP_VirtualProbe_t mode, out CAEN_DGTZ_DPP_PHA_VirtualProbe1_t vp1, out CAEN_DGTZ_DPP_PHA_VirtualProbe2_t vp2, out CAEN_DGTZ_DPP_PHA_DigitalProbe_t dp);


        /****************************************************************************
        * \brief     Set the information about the output signal of the DPP-PSD acquisition mode.
        *
        * \param     [IN] handle : digitizer handle
        * \param     [IN] mode: The Virtual Probe mode
        * \param     [IN] vp: The Virtual Probe mode     NOTE: ignored for x751, VirtualProbes are always Input and Baseline
        * \param     [IN] dp1: The Digital Probe1 mode
        * \param     [IN] dp2: The Digital Probe2 mode
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        [Obsolete("Deprecated in DPP firmware")]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_SetDPP_PSD_VirtualProbe(int handle, CAEN_DGTZ_DPP_VirtualProbe_t mode, CAEN_DGTZ_DPP_PSD_VirtualProbe_t vp, CAEN_DGTZ_DPP_PSD_DigitalProbe1_t dp1, CAEN_DGTZ_DPP_PSD_DigitalProbe2_t dp2);


        /****************************************************************************
        * \brief     Get the information about the output signal of the DPP-PSD acquisition mode.
        *
        * \param     [IN] handle : digitizer handle
        * \param     [OUT] mode: The Virtual Probe mode
        * \param     [OUT] vp:  The Virtual Probe mode
        * \param     [OUT] dp1: The Digital Probe1 mode
        * \param     [OUT] dp2: The Digital Probe2 mode
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        [Obsolete("Deprecated in DPP firmware")]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_GetDPP_PSD_VirtualProbe(int handle, out CAEN_DGTZ_DPP_VirtualProbe_t mode, out CAEN_DGTZ_DPP_PSD_VirtualProbe_t vp, out CAEN_DGTZ_DPP_PSD_DigitalProbe1_t dp1, out CAEN_DGTZ_DPP_PSD_DigitalProbe2_t dp2);


        /****************************************************************************
        * \brief     Set the information about the output signal of the DPP-CI acquisition mode.
        *
        * \param     [IN] handle : digitizer handle
        * \param     [IN] mode: The Virtual Probe mode
        * \param     [IN] vp: The Virtual Probe mode
        * \param     [IN] dp1: The Digital Probe1 mode
        * \param     [IN] dp2: The Digital Probe2 mode
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        [Obsolete("Deprecated in DPP firmware")]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_SetDPP_CI_VirtualProbe(int handle, CAEN_DGTZ_DPP_VirtualProbe_t mode, CAEN_DGTZ_DPP_CI_VirtualProbe_t vp, CAEN_DGTZ_DPP_CI_DigitalProbe1_t dp1, CAEN_DGTZ_DPP_CI_DigitalProbe2_t dp2);


        /****************************************************************************
        * \brief     Get the information about the output signal of the DPP-CI acquisition mode.
        *
        * \param     [IN] handle : digitizer handle
        * \param     [OUT] mode: The Virtual Probe mode
        * \param     [OUT] vp:  The Virtual Probe mode
        * \param     [OUT] dp1: The Digital Probe1 mode
        * \param     [OUT] dp2: The Digital Probe2 mode
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        [Obsolete("Deprecated in DPP firmware")]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_GetDPP_CI_VirtualProbe(int handle, out CAEN_DGTZ_DPP_VirtualProbe_t mode, out CAEN_DGTZ_DPP_CI_VirtualProbe_t vp, out CAEN_DGTZ_DPP_CI_DigitalProbe1_t dp1, out CAEN_DGTZ_DPP_CI_DigitalProbe2_t dp2);


        /*****************************************************************************
        * \brief     Set the virtual probe to be displayed on the given trace
        *
        * \param     [IN] handle : digitizer handle
        * \param     [IN] trace: The Trace to be affected
        * \param     [IN] probe:  The Virtual Probe to be set on the given trace
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_SetDPP_VirtualProbe(int handle, int trace, int probe);


        /*****************************************************************************
        * \brief     Get the virtual probe currently displayed on the given trace
        *
        * \param     [IN] handle : digitizer handle
        * \param     [IN] trace: The Trace to be get the probe of
        * \param     [OUT] probe: The Virtual Probe displayed on the given trace
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_GetDPP_VirtualProbe(int handle, int trace, ref int probe);

        /*****************************************************************************
        * \brief     Get the list of virtual probes supported on board's given trace
        *
        * \param     [IN] handle : digitizer handle
        * \param     [IN] trace: The Trace to be get the probes list of
        * \param     [OUT] probes: The list of Virtual Probes supported by the trace
        *                          It Must be an array of length MAX_SUPPORTED_PROBES
        * \param     [OUT] numProbes: The number of Probes supported by the trace.
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_GetDPP_SupportedVirtualProbes(int handle, int trace, [Out] int[] probes, ref int numProbes);


        /*****************************************************************************
        * \brief     Get the name of the given virtual probe
        *
        * \param     [IN] probe: The Virtual Probe to get the name of
        * \param     [OUT] name: The name of the given probe
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_GetDPP_VirtualProbeName(int probe, string name);


        /****************************************************************************
        * \brief     Allocate the memory for the event
        *
        * \param     [IN] handle : digitizer handle
        * \param     [IN] Evt: the reference to the Event pointer 
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_AllocateEvent(int handle, out IntPtr Evt);


        /****************************************************************************
        * \brief     Sets the IO Level
        *
        * \param     [IN] handle  : digitizer handle
        * \param     [IN] level   : The level to set
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_SetIOLevel(int handle, CAEN_DGTZ_IOLevel_t level);


        /****************************************************************************
        * \brief     Gets the IO Level
        *
        * \param     [IN] handle  : digitizer handle
        * \param     [OUT] level  : The IO level of the digitizer
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_GetIOLevel(int handle, out CAEN_DGTZ_IOLevel_t level);


        /****************************************************************************
        * \brief     Sets the trigger polarity of a specified channel
        *
        * \param     [IN] handle  : digitizer handle
        * \param    [IN] channel : select channel to set the trigger polarity
        * \param     [IN] Polarity   : The polarity to set
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_SetTriggerPolarity(int handle, uint channel, CAEN_DGTZ_TriggerPolarity_t Polarity);


        /****************************************************************************
        * \brief     Gets the trigger polarity of a specified channel
        *
        * \param     [IN] handle  : digitizer handle
        * \param    [IN] channel : select channel to get the trigger polarity
        * \param     [OUT] Polarity   : The polarity of the specified channel
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_GetTriggerPolarity(int handle, uint channel, out CAEN_DGTZ_TriggerPolarity_t Polarity);


        /****************************************************************************
        * \brief     Rearm the Interrupt 
        *
        * \param     [IN] handle : digitizer handle
        * \return  0 = Success; negative numbers are error codes
        ******************************************************************************/
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern CAEN_DGTZ_ErrorCode CAEN_DGTZ_RearmInterrupt(int handle);


    }
}
