using System;
using System.Collections.Generic;
using System.Linq;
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
using System.IO.Ports;
using System.IO;
using System.Text.RegularExpressions;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Windows.Threading;
using System.Threading;
using System.Diagnostics;

namespace ATETEST
{
    public class ExternalExeExecutor
    {

        public class ExecutionResult
        {
            public int ExitCode { get; set; }
            public string StandardOutput { get; set; }
            public string StandardError { get; set; }
            public bool IsSuccess => ExitCode == 0;
        }
        static string apppathx = System.AppDomain.CurrentDomain.BaseDirectory;
        public static ExecutionResult Execute(string exePath, string arguments = "", int timeout = 30000)
        {
            var processInfo = new ProcessStartInfo
            {
                FileName = apppathx + "cmd.exe",
                Arguments = $"/C \"\"{exePath}\" {arguments}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.GetEncoding(850), // DOS编码
                StandardErrorEncoding = Encoding.GetEncoding(850)
            };

            using (var process = new Process())
            {
                var outputBuilder = new StringBuilder();
                var errorBuilder = new StringBuilder();

                process.StartInfo = processInfo;

                // 使用事件处理实时输出
                process.OutputDataReceived += (sender, e) =>
                {
                    if (e.Data != null) outputBuilder.AppendLine(e.Data);
                };

                process.ErrorDataReceived += (sender, e) =>
                {
                    if (e.Data != null) errorBuilder.AppendLine(e.Data);
                };

                process.Start();

                // 开始异步读取
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();

                // 等待进程退出
                bool exited = process.WaitForExit(timeout);
                if (!exited)
                {
                    try
                    {
                        process.Kill();
                        return new ExecutionResult
                        {
                            ExitCode = -1,
                            StandardOutput = outputBuilder.ToString(),
                            StandardError = $"执行超时 ({timeout}ms)" + errorBuilder
                        };
                    }
                    catch
                    {
                        return new ExecutionResult
                        {
                            ExitCode = -1,
                            StandardOutput = outputBuilder.ToString(),
                            StandardError = "无法终止进程" + errorBuilder
                        };
                    }
                }

                // 确保所有输出被读取
                process.WaitForExit(); // 确保异步读取完成

                return new ExecutionResult
                {
                    ExitCode = process.ExitCode,
                    StandardOutput = outputBuilder.ToString(),
                    StandardError = errorBuilder.ToString()
                };
            }
        }

        // 异步版本
        /*  public static async Task<ExecutionResult> ExecuteAsync(string exePath, string arguments = "", int timeout = 30000)
          {
              return await Task.Run(() => Execute(exePath, arguments, timeout));
          }*/

        public static ExecutionResult ExecuteInteractive(string exePath, string[] inputs)
        {
            var processInfo = new ProcessStartInfo
            {
                FileName = @"D:\work\wpf_commond\bin\x86\Release\cmd.exe",
                Arguments = $"/K \"\"{exePath}\"",
                RedirectStandardInput = true, // 重定向输入
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = false, // 显示窗口以便用户交互
                StandardOutputEncoding = Encoding.UTF8
            };

            using (var process = new Process())
            {
                process.StartInfo = processInfo;
                process.Start();

                // 写入用户输入
                foreach (var input in inputs)
                {
                    process.StandardInput.WriteLine(input);
                }
                process.StandardInput.Close(); // 重要：关闭输入流

                // 读取输出
                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();

                process.WaitForExit();

                return new ExecutionResult
                {
                    ExitCode = process.ExitCode,
                    StandardOutput = output,
                    StandardError = error
                };
            }
        }









    }
}
