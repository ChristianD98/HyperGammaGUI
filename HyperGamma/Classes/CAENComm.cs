using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace HyperGamma.Classes
{
    internal class CAENComm
    {
        /******************************************************************************
        *
        * CAEN SpA - Software Division
        * Via Vetraia, 11 - 55049 - Viareggio ITALY
        * +390594388398 - www.caen.it
        *
        ***************************************************************************//*!
        *
        * \file     CAENComm.h
        * \brief    CAENComm - Communication Layer
        * \author   Carlo Tintori & Alberto Lucchesi (support.computing@caen.it)
        * \date     2009
        *
        * This library provides the low level functions for the access to the devices.
        ******************************************************************************/
        public const int CAEN_COMM_VERSION_MAJOR = 1;  //!< Major version
        public const int CAEN_COMM_VERSION_MINOR = 7;  //!< Minor version
        public const int CAEN_COMM_VERSION_PATCH = 0;  //!< Patch version

        // The version string as Major.Minor.Patch
        public static readonly string CAEN_COMM_VERSION =
            $"{CAEN_COMM_VERSION_MAJOR}.{CAEN_COMM_VERSION_MINOR}.{CAEN_COMM_VERSION_PATCH}";

        // The version number: for example version 1.2.3 gives 10203
        public const int CAEN_COMM_VERSION_NUMBER =
            CAEN_COMM_VERSION_MAJOR * 10000 + CAEN_COMM_VERSION_MINOR * 100 + CAEN_COMM_VERSION_PATCH;

        /// <summary>
        /// Link Types
        /// </summary>
        public enum CAENComm_ConnectionType
        {
            CAENComm_USB = 0,
            CAENComm_OpticalLink = 1,
            [Obsolete("Deprecated since 1.7. Use CAENComm_USB_A4818 instead.")]
            CAENComm_USB_A4818_V2718 = 2,
            [Obsolete("Deprecated since 1.7. Use CAENComm_USB_A4818 instead.")]
            CAENComm_USB_A4818_V3718 = 3,
            [Obsolete("Deprecated since 1.7. Use CAENComm_USB_A4818 instead.")]
            CAENComm_USB_A4818_V4718 = 4,
            CAENComm_USB_A4818 = 5,
            CAENComm_ETH_V4718 = 6,
            CAENComm_USB_V4718 = 7
        }

        /// <summary>
        /// Error Types
        /// </summary>
        public enum CAENComm_ErrorCode
        {
            CAENComm_Success = 0,                         //!< Operation completed successfully
            CAENComm_VMEBusError = -1,                    //!< VME bus error during the cycle
            CAENComm_CommError = -2,                      //!< Communication error
            CAENComm_GenericError = -3,                   //!< Unspecified error
            CAENComm_InvalidParam = -4,                   //!< Invalid parameter
            CAENComm_InvalidLinkType = -5,                //!< Invalid Link Type
            CAENComm_InvalidHandler = -6,                 //!< Invalid device handler
            CAENComm_CommTimeout = -7,                    //!< Communication Timeout
            CAENComm_DeviceNotFound = -8,                 //!< Unable to Open the requested Device
            CAENComm_MaxDevicesError = -9,                //!< Maximum number of devices exceeded
            CAENComm_DeviceAlreadyOpen = -10,             //!< The device is already opened
            CAENComm_NotSupported = -11,                  //!< Not supported function
            CAENComm_UnusedBridge = -12,                  //!< There aren't board controlled by that CAEN Bridge
            CAENComm_Terminated = -13,                    //!< Communication terminated by the Device
            CAENComm_UnsupportedBaseAddress = -14         //!< The Base Address is not supported, it's a Desktop device?
        }

        /// <summary>
        /// Info types for CAENComm
        /// </summary>
        public enum CAENCOMM_INFO
        {
            CAENComm_PCI_Board_SN = 0,            //!< s/n of the PCI/PCIe board
            CAENComm_PCI_Board_FwRel = 1,         //!< Firmware Release for the PCI/PCIe board
            CAENComm_VME_Bridge_SN = 2,           //!< s/n of the VME bridge
            CAENComm_VME_Bridge_FwRel1 = 3,       //!< Firmware Release for the VME bridge
            CAENComm_VME_Bridge_FwRel2 = 4,       //!< Firmware Release for the optical chipset inside the VME bridge (V2718 only)
            CAENComm_VMELIB_handle = 5            //!< The VMELib handle used by CAENCOMM
        }

        /// <summary>
        /// IRQ Levels
        /// </summary>
        [Flags]
        public enum IRQLevels
        {
            IRQ1 = 0x01,   //!< Interrupt level 1
            IRQ2 = 0x02,   //!< Interrupt level 2
            IRQ3 = 0x04,   //!< Interrupt level 3
            IRQ4 = 0x08,   //!< Interrupt level 4
            IRQ5 = 0x10,   //!< Interrupt level 5
            IRQ6 = 0x20,   //!< Interrupt level 6
            IRQ7 = 0x40    //!< Interrupt level 7
        }

        private const string DLL_NAME = "C:\\Program Files\\CAEN\\Comm\\lib\\x86_64\\CAENComm.dll";

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.StdCall)]
        public static extern CAENComm_ErrorCode CAENComm_DecodeError(int ErrCode, StringBuilder ErrMsg);

        [Obsolete("Deprecated since 1.6.0. Use CAENComm_OpenDevice2 instead.")]
        [DllImport(DLL_NAME, CallingConvention = CallingConvention.StdCall)]
        public static extern CAENComm_ErrorCode CAENComm_OpenDevice(CAENComm_ConnectionType LinkType, int LinkNum, int ConetNode, uint VMEBaseAddress, out IntPtr handle);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.StdCall)]
        public static extern CAENComm_ErrorCode CAENComm_OpenDevice2(CAENComm_ConnectionType LinkType, IntPtr arg, int ConetNode, uint VMEBaseAddress, out int handle);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.StdCall)]
        public static extern CAENComm_ErrorCode CAENComm_CloseDevice(int handle);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.StdCall)]
        public static extern CAENComm_ErrorCode CAENComm_Write32(int handle, uint Address, uint Data);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.StdCall)]
        public static extern CAENComm_ErrorCode CAENComm_Write16(int handle, uint Address, ushort Data);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.StdCall)]
        public static extern CAENComm_ErrorCode CAENComm_Read32(int handle, uint Address, out uint Data);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.StdCall)]
        public static extern CAENComm_ErrorCode CAENComm_Read16(int handle, uint Address, out ushort Data);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.StdCall)]
        public static extern CAENComm_ErrorCode CAENComm_MultiRead32(int handle, uint[] Address, int nCycles, uint[] data, CAENComm_ErrorCode[] ErrorCode);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.StdCall)]
        public static extern CAENComm_ErrorCode CAENComm_MultiRead16(int handle, uint[] Address, int nCycles, ushort[] data, CAENComm_ErrorCode[] ErrorCode);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.StdCall)]
        public static extern CAENComm_ErrorCode CAENComm_MultiWrite16(int handle, uint[] Address, int nCycles, ushort[] data, CAENComm_ErrorCode[] ErrorCode);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.StdCall)]
        public static extern CAENComm_ErrorCode CAENComm_MultiWrite32(int handle, uint[] Address, int nCycles, uint[] data, CAENComm_ErrorCode[] ErrorCode);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.StdCall)]
        public static extern CAENComm_ErrorCode CAENComm_BLTRead(int handle, uint Address, uint[] Buff, int BltSize, out int nw);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.StdCall)]
        public static extern CAENComm_ErrorCode CAENComm_MBLTRead(int handle, uint Address, uint[] Buff, int BltSize, out int nw);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.StdCall)]
        public static extern CAENComm_ErrorCode CAENComm_VMEIRQCheck(int VMEhandle, out byte Mask);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.StdCall)]
        public static extern CAENComm_ErrorCode CAENComm_IRQDisable(int handle);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.StdCall)]
        public static extern CAENComm_ErrorCode CAENComm_IRQEnable(int handle);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.StdCall)]
        public static extern CAENComm_ErrorCode CAENComm_VMEIACKCycle16(int VMEhandle, IRQLevels Level, out int BoardID);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.StdCall)]
        public static extern CAENComm_ErrorCode CAENComm_VMEIACKCycle32(int VMEhandle, IRQLevels Level, out int BoardID);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.StdCall)]
        public static extern CAENComm_ErrorCode CAENComm_IACKCycle(int handle, IRQLevels Level, out int BoardID);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.StdCall)]
        public static extern CAENComm_ErrorCode CAENComm_IRQWait(int handle, uint Timeout);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.StdCall)]
        public static extern CAENComm_ErrorCode CAENComm_VMEIRQWait(CAENComm_ConnectionType LinkType, int LinkNum, int ConetNode, byte IRQMask, uint Timeout, out int VMEHandle);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.StdCall)]
        public static extern CAENComm_ErrorCode CAENComm_Info(int handle, CAENCOMM_INFO info, IntPtr data);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.StdCall)]
        public static extern CAENComm_ErrorCode CAENComm_SWRelease(StringBuilder SwRel);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.StdCall)]
        public static extern CAENComm_ErrorCode CAENComm_RebootDevice(uint LinkNum, int UseBackup);
    }
}
