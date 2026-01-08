using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATETEST
{
    class Crc8Calculator
    {
        private const byte Polynomial = 0x31; // x⁸ + x⁵ + x⁴ + 1
        private readonly byte[] _table = new byte[256];

        public Crc8Calculator()
        {
            GenerateTable();
        }

        /// <summary>
        /// 生成 CRC-8-MAXIM 查找表
        /// </summary>
        private void GenerateTable()
        {
            for (int i = 0; i < 256; i++)
            {
                byte crc = (byte)i;

                for (int j = 0; j < 8; j++)
                {
                    if ((crc & 0x80) != 0)
                    {
                        crc = (byte)((crc << 1) ^ Polynomial);
                    }
                    else
                    {
                        crc = (byte)(crc << 1);
                    }
                }

                _table[i] = crc;
            }
        }

        /// <summary>
        /// 反转字节的位顺序
        /// </summary>
        private static byte ReflectByte(byte value)
        {
            byte result = 0;
            for (int i = 0; i < 8; i++)
            {
                if ((value & (1 << i)) != 0)
                {
                    result |= (byte)(1 << (7 - i));
                }
            }
            return result;
        }

        /// <summary>
        /// 计算数据的 CRC-8-MAXIM 校验值
        /// </summary>
        public byte ComputeChecksum(byte[] data)
        {
            return ComputeChecksum(data, 0, data?.Length ?? 0);
        }

        /// <summary>
        /// 计算数据的 CRC-8-MAXIM 校验值
        /// </summary>
        public byte ComputeChecksum(byte[] data, int offset, int length)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            if (offset < 0 || length < 0 || offset + length > data.Length)
                throw new ArgumentOutOfRangeException();

            byte crc = 0x00; // 初始值

            for (int i = offset; i < offset + length; i++)
            {
                byte b = data[i];

                // 输入反射：反转输入字节的位
                b = ReflectByte(b);

                // 查表法计算 CRC
                crc = _table[crc ^ b];
            }

            // 输出反射：反转输出 CRC 的位
            crc = ReflectByte(crc);

            // 最终异或值已经是 0x00，所以不需要额外操作

            return crc;
        }

        /// <summary>
        /// 计算数据的 CRC-8-MAXIM 校验值（按位计算法，用于验证）
        /// </summary>
        public byte ComputeChecksumBitwise(byte[] data)
        {
            return ComputeChecksumBitwise(data, 0, data?.Length ?? 0);
        }

        /// <summary>
        /// 计算数据的 CRC-8-MAXIM 校验值（按位计算法，用于验证）
        /// </summary>
        public byte ComputeChecksumBitwise(byte[] data, int offset, int length)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            if (offset < 0 || length < 0 || offset + length > data.Length)
                throw new ArgumentOutOfRangeException();

            byte crc = 0x00; // 初始值

            for (int i = offset; i < offset + length; i++)
            {
                byte b = data[i];

                // 输入反射：反转输入字节的位
                b = ReflectByte(b);

                crc ^= b;

                for (int j = 0; j < 8; j++)
                {
                    if ((crc & 0x80) != 0)
                    {
                        crc = (byte)((crc << 1) ^ Polynomial);
                    }
                    else
                    {
                        crc = (byte)(crc << 1);
                    }
                }
            }

            // 输出反射：反转输出 CRC 的位
            crc = ReflectByte(crc);

            return crc;
        }

















    }
}
