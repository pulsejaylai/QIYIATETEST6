using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATETEST
{
    class CRC16XMODEM
    {
        private const ushort Polynomial = 0x1021;
        private static readonly ushort[] _table = GenerateTable();

        private static ushort[] GenerateTable()
        {
            var table = new ushort[256];
            for (int i = 0; i < 256; i++)
            {
                ushort crc = (ushort)(i << 8);
                for (int j = 0; j < 8; j++)
                {
                    crc = (crc & 0x8000) != 0
                        ? (ushort)((crc << 1) ^ Polynomial)
                        : (ushort)(crc << 1);
                }
                table[i] = crc;
            }
            return table;
        }

        public static ushort Compute(byte[] data)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));

            ushort crc = 0x0000;  // 初始值

            foreach (byte b in data)
            {
                int index = ((crc >> 8) ^ b) & 0xFF;
                crc = (ushort)((crc << 8) ^ _table[index]);
            }

            return crc;
        }

        public static ushort Compute(byte[] data, int offset, int count)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (offset < 0 || count < 0 || offset + count > data.Length)
                throw new ArgumentOutOfRangeException();

            ushort crc = 0x0000;

            for (int i = 0; i < count; i++)
            {
                byte b = data[offset + i];
                int index = ((crc >> 8) ^ b) & 0xFF;
                crc = (ushort)((crc << 8) ^ _table[index]);
            }

            return crc;
        }



        public static ushort Compute(string text)
        {
            return Compute(System.Text.Encoding.UTF8.GetBytes(text));
        }



















    }
}
