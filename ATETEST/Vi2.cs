using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Windows;


namespace ATETEST
{
    class Vi2
    {
        [DllImport(@"c:\windows\system32\visa32.dll", EntryPoint = "viOpenDefaultRM", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Winapi)]
        public extern static int viOpenDefaultRM(out int source);
        [DllImport(@"c:\windows\system32\visa32.dll", EntryPoint = "viFindRsrc", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Winapi)]
        public extern static int viFindRsrc(int sesn, string expr, out Int32 findList, out Int32 retcnt, StringBuilder x);
        [DllImport(@"c:\windows\system32\visa32.dll", EntryPoint = "viFindNext", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Winapi)]
        public extern static int viFindNext(int sesn, StringBuilder x);
        [DllImport(@"c:\windows\system32\visa32.dll", EntryPoint = "viWrite", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Winapi)]
        public extern static int viWrite(int sesn, byte[] buffer, int count, out int retCount);
        [DllImport(@"c:\windows\system32\visa32.dll", EntryPoint = "viRead", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Winapi)]
        public extern static int viRead(int sesn, byte[] buffer, int count, out int retCount);
        [DllImport(@"c:\windows\system32\visa32.dll", EntryPoint = "viOpen", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Winapi)]
        public extern static int viOpen(int sesn, string viDesc, int mode, int timeout, out int vi);
        [DllImport(@"c:\windows\system32\visa32.dll", EntryPoint = "viClose", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Winapi)]
        public extern static int viClose(int vi);
        [DllImportAttribute("VISA32.DLL", EntryPoint = "#134", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]
        public static extern int viSetAttribute(int vi, int attrName, int attrValue);

        [DllImport("VISA32.DLL", EntryPoint = "viAssertIFC", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]
        public static extern int viAssertIFC(int vi, short mode);
        [DllImport("gpib-32.dll", EntryPoint = "ibsic")]
        public static extern int _ibsic(int ud);

        [DllImport("gpib-32.dll", EntryPoint = "ibfind", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern int ibfind(string udname);



        public static int VIInit()
        {
            int visasource = -1, viError;
            try
            {
                viError = viOpenDefaultRM(out visasource);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            return visasource;
        }

       

        /* public static int viRead(int sesn, byte[] buffer, int count,out int retCount)
        {
            int visasource = -1, viError=-1;
            try
            {
                viError = viReadx(sesn, buffer, count, out retCount);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            return retCount;
        }
        */
        public static string VIEQULIST(int visasource)
        {
            string equlist = "";
            int u, v;
            StringBuilder str2 = new StringBuilder(500);
            viFindRsrc(visasource, "?*INSTR", out u, out v, str2);
            equlist = equlist + str2.ToString();
            int listno = 1;
            while (listno < v)
            {
                viFindNext(u, str2);
                equlist = equlist + "," + str2.ToString();
                listno++;
            }
            return equlist;
        }

















    }
}
