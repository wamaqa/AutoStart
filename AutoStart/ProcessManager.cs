using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace AutoStart
{
    public class ProcessManager
    {
        public void StartProcess(Command command)
        {
            ProcessStartInfo info = new()
            {
                FileName = command.Exec,
                Arguments = command.Arguments,
                WorkingDirectory = command.WorkingDirectory
            };
            using Process? process = Process.Start(info);
            if (process != null)
            {
                command.Pid = process.Id;
                process.Exited += (sender, e) =>
                {
                    Console.WriteLine($"{command.Exec} is exit, args:{command.Arguments}, pid : {command.Pid}");
                    command.Pid = 0;
                };
            }
            else
            {
                Console.WriteLine($"Failed to start process: {command.Exec} {command.Arguments}");
            }
        }

        public bool StopProcess(Command command)
        {
            try
            {
                Process process = Process.GetProcessById(command.Pid);
                process?.Kill(true);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to stop process: " + ex.Message);
                return false;
            }
        }

        public bool StopProcess(int pid)
        {
            try
            {
                Process process = Process.GetProcessById(pid);
                process?.Kill(true);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to stop process: " + ex.Message);
                return false;
            }
        }

        public void StopAllProcesses(List<Command> commands)
        {
            foreach (var command in commands)
            {
                if (command.Pid != 0)
                {
                    StopProcess(command);
                }
            }
        }

        public bool IsRunning(Command command)
        {
            try
            {
                if (command.Pid <= 4) return false;
                Process process = Process.GetProcessById(command.Pid);
                return process != null && process.ProcessName != "";
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
                return false;
            }
        }

        internal static string GetArgString(Process process)
        {
            string args = process?.StartInfo?.Arguments ?? "";
            if (process?.StartInfo?.ArgumentList?.Count > 0)
            {
                foreach (var arg in process.StartInfo.ArgumentList)
                {
                    args += " " + arg;
                }
            }
            return args;
        }
    }
}
