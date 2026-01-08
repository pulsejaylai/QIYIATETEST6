using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Management;

namespace ATETEST
{
    class Art
    {
       // AD硬件连续触发转换方式参数结构
		public struct PCI2300_PARA_AD      // 用于AD转换的硬件参数
		{
			public Int32 FirstChannel;       // 首通道[0,31]
			public Int32 LastChannel;        // 末通道[0,31],要求末通道必须大于或等于首通道
		}
		
		//***********************************************************
		// 用于开关量的参数结构
		public struct PCI2300_PARA_DO      // 数字量输出参数
		{
			public Byte DO0;       // 0通道
			public Byte DO1;       // 1通道
			public Byte DO2;       // 2通道
			public Byte DO3;       // 3通道
			public Byte DO4;       // 4通道
			public Byte DO5;       // 5通道
			public Byte DO6;       // 6通道
			public Byte DO7;       // 7通道
			public Byte DO8;       // 8通道
			public Byte DO9;       // 9通道
			public Byte DO10;       // 10通道
			public Byte DO11;       // 11通道
			public Byte DO12;       // 12通道
			public Byte DO13;       // 13通道
			public Byte DO14;       // 14通道
			public Byte DO15;       // 15通道
		}

		public struct PCI2300_PARA_DI      // 数字量输入参数
		{
			public Byte DI0;       // 0通道
			public Byte DI1;       // 1通道
			public Byte DI2;       // 2通道
			public Byte DI3;       // 3通道
			public Byte DI4;       // 4通道
			public Byte DI5;       // 5通道
			public Byte DI6;       // 6通道
			public Byte DI7;       // 7通道
			public Byte DI8;       // 8通道
			public Byte DI9;       // 9通道
			public Byte DI10;       // 10通道
			public Byte DI11;       // 11通道
			public Byte DI12;       // 12通道
			public Byte DI13;       // 13通道
			public Byte DI14;       // 14通道
			public Byte DI15;       // 15通道
		}
		//***********************************************************
		//***********************************************************

		public static string Distinguish64or32System()
		{
			try
			{
				string addressWidth = String.Empty;
				ConnectionOptions mConnOption = new ConnectionOptions();
				ManagementScope mMs = new ManagementScope("\\\\localhost", mConnOption);
				ObjectQuery mQuery = new ObjectQuery("select AddressWidth from Win32_Processor");
				ManagementObjectSearcher mSearcher = new ManagementObjectSearcher(mMs, mQuery);
				ManagementObjectCollection mObjectCollection = mSearcher.Get();
				foreach (ManagementObject mObject in mObjectCollection)
				{
					addressWidth = mObject["AddressWidth"].ToString();
				}
			
				return addressWidth;
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.ToString());
				return String.Empty;
			}
		}
	
		
		
		
		
		
		
		
		
		
		
		
		//######################## 常规通用函数 #################################
		// 适用于本设备的最基本操作
		[DllImport("PCI2300_32.DLL")]
		public static extern IntPtr PCI2300_CreateDevice(Int32 DeviceID);  // 创建设备对象
		[DllImport("PCI2300_32.DLL")]
		public static extern Int32 PCI2300_GetDeviceCount(IntPtr hDevice); // 取得设备总台数
		[DllImport("PCI2300_32.DLL")]
		public static extern Boolean PCI2300_ListDeviceDlg(IntPtr hDevice); // 列表系统当中的所有的该PCI设备
		[DllImport("PCI2300_32.DLL")]
		public static extern Boolean PCI2300_ReleaseDevice(IntPtr hDevice); // 关闭设备,禁止传输,且释放资源

		//#################### AD数据读取函数(上层用户接口) #####################
		// 适于大多数普通用户，这些接口最简单、最快捷、最可靠，让用户不必知道设备
		// 低层复杂的硬件控制协议和繁多的软件控制编程，仅用下面的初始化设备和读取
		// AD数据两个函数便能轻松高效地实现高速、连续的数据采集
		[DllImport("PCI2300_32.DLL")]
		public static extern UInt16 PCI2300_ReadDevOneAD( // 从设备上读取一个点的AD数据
										IntPtr hDevice,
										int ADChannel);

		[DllImport("PCI2300_32.DLL")]
		public static extern Boolean PCI2300_ReadDevBulkAD( // 从设备上批量读取AD数据(也可单点)
										IntPtr hDevice,
										UInt16[] ADBuffer,
										UInt32 ReadSizeWords,
										ref PCI2300_PARA_AD pPara);

		[DllImport("PCI2300_32.DLL")]
		public static extern Boolean PCI2300_QuickExitDevAD(IntPtr hDevice);

		//################# AD的硬件参数操作函数 ########################
		[DllImport("PCI2300_32.DLL")]
		public static extern Boolean PCI2300_SaveParaAD(IntPtr hDevice, ref PCI2300_PARA_AD pParameter);
		[DllImport("PCI2300_32.DLL")]
		public static extern Boolean PCI2300_LoadParaAD(IntPtr hDevice, ref PCI2300_PARA_AD pParameter);
		[DllImport("PCI2300_32.DLL")]
		public static extern Boolean PCI2300_ResetParaAD(IntPtr hDevice, ref PCI2300_PARA_AD pParameter);

		//################### 数字I/O输入输出函数（上层用户接口） ######################
		// 用户可以使用WriteRegisterULong和ReadRegisterULong等函数直接控制寄存器进行I/O
		// 输入输出，但使用下面两个函数更省事，它不需要您关心寄存器分配和位操作等，而只
		// 需象VB等语言的属性操作那么简单地实现各开关量通道的控制。
		[DllImport("PCI2300_32.DLL")]
		public static extern Boolean PCI2300_SetDeviceDO(             // 输出开关量状态
										IntPtr hDevice,     // 设备句柄								        
										ref PCI2300_PARA_DO pPara);  // 开关状态

		[DllImport("PCI2300_32.DLL")]
		public static extern Boolean PCI2300_GetDeviceDI(             // 取得开关量状态     
										IntPtr hDevice,     // 设备句柄								        
										ref PCI2300_PARA_DI pPara);  // 开关状态

		//################# 内存映射寄存器直接操作及读写函数 ########################
		// 适用于用户对本设备更直接、更特殊、更低层、更复杂的控制。比如根据特殊的
		// 控制对象需要特殊的控制流程和控制效率时，则用户可以使用这些接口予以实现。
		[DllImport("PCI2300_32.DLL")]
		public static extern Boolean PCI2300_GetDeviceBar(                          // 取得指定的指定设备寄存器组BAR地址
														   IntPtr hDevice,          // 设备对象句柄,它由CreateDevice函数创建
														   UInt32[] pulPCIBar); // 返回PCI BAR所有地址,具体PCI BAR中有多少可用地址请看硬件说明书
		[DllImport("PCI2300_32.DLL")]
		public static extern Boolean PCI2300_GetDevVersion(                     // 获取设备固件及程序版本
															IntPtr hDevice,         // 设备对象句柄,它由CreateDevice函数创建
															ref UInt32 pulFmwVersion,       // 固件版本
															ref UInt32 pulDriverVersion);   // 驱动版本

		[DllImport("PCI2300_32.DLL")]
		public static extern Boolean PCI2300_WriteRegisterByte(                     // 往设备的映射寄存器空间指定端口写入单节字数据
															IntPtr hDevice,         // 设备对象句柄,它由CreateDevice函数创建
															UInt32 LinearAddr,      // 指定映射寄存器的线性基地址
															UInt32 OffsetBytes,     // 相对于基地址的偏移位置
															Byte Value);            // 往指定地址写入单字节数据（其地址由线性基地址和偏移位置决定）

		[DllImport("PCI2300_32.DLL")]
		public static extern Boolean PCI2300_WriteRegisterWord(                     // 写双字节数据（其余同上）
															IntPtr hDevice,
															UInt32 LinearAddr,
															UInt32 OffsetBytes,
															UInt16 Value);

		[DllImport("PCI2300_32.DLL")]
		public static extern Boolean PCI2300_WriteRegisterULong(                        // 写四节字数据（其余同上）
															IntPtr hDevice,
															UInt32 LinearAddr,
															UInt32 OffsetBytes,
															UInt32 Value);

		[DllImport("PCI2300_32.DLL")]
		public static extern Byte PCI2300_ReadRegisterByte(                         // 读入单字节数据（其余同上）
															IntPtr hDevice,
															UInt32 LinearAddr,
															UInt32 OffsetBytes);

		[DllImport("PCI2300_32.DLL")]
		public static extern UInt16 PCI2300_ReadRegisterWord(                       // 读入双字节数据（其余同上）
															IntPtr hDevice,
															UInt32 LinearAddr,
															UInt32 OffsetBytes);

		[DllImport("PCI2300_32.DLL")]
		public static extern UInt32 PCI2300_ReadRegisterULong(                      // 读入四字节数据（其余同上）
															IntPtr hDevice,
															UInt32 LinearAddr,
															UInt32 OffsetBytes);
		//############### I/O端口直接操作及读写函数(底层用户接口) #####################
		// 适用于用户对本设备更直接、更特殊、更低层、更复杂的控制。比如根据特殊的
		// 控制对象需要特殊的控制流程和控制效率时，则用户可以使用这些接口予以实现。
		// 但这些函数主要适用于传统设备，如ISA总线、并口、串口等设备
		[DllImport("PCI2300_32.DLL")]
		public static extern Boolean PCI2300_WritePortByte(IntPtr hDevice, UInt32 pbPort, UInt32 offserBytes, Byte Value);
		[DllImport("PCI2300_32.DLL")]
		public static extern Boolean PCI2300_WritePortWord(IntPtr hDevice, UInt32 pbPort, UInt32 offserBytes, UInt16 Value);
		[DllImport("PCI2300_32.DLL")]
		public static extern Boolean PCI2300_WritePortULong(IntPtr hDevice, UInt32 pbPort, UInt32 offserBytes, UInt32 Value);

		[DllImport("PCI2300_32.DLL")]
		public static extern Byte PCI2300_ReadPortByte(IntPtr hDevice, UInt32 pbPort, UInt32 offserBytes);
		[DllImport("PCI2300_32.DLL")]
		public static extern UInt16 PCI2300_ReadPortWord(IntPtr hDevice, UInt32 pbPort, UInt32 offserBytes);
		[DllImport("PCI2300_32.DLL")]
		public static extern UInt32 PCI2300_ReadPortULong(IntPtr hDevice, UInt32 pbPort, UInt32 offserBytes);
		//################# 线程操作函数 ########################

		[DllImport("PCI2300_32.DLL")]
		public static extern IntPtr PCI2300_CreateSystemEvent(); // 创建内核事件对象
		[DllImport("PCI2300_32.DLL")]
		public static extern Boolean PCI2300_ReleaseSystemEvent(IntPtr hEvent);














	}
}
