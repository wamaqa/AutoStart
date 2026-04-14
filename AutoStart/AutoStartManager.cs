using System;
using System.Collections.Generic;
using System.Text;

namespace AutoStart
{
    internal class AutoStartManager
    {

        internal ProcessManager m_processManager = new ProcessManager();

        public void StartMonitoring()
        {
            {
                Config config = Config.Load();
                if (config.Interval < 1000)
                {
                    config.Interval = 1000;
                }
                Console.WriteLine("StartMonitoring...");
                Console.WriteLine($"guard cmd sum:{config.Group.Sum(x=>x.Commands.Count)}");
                foreach (var item in config.Group.SelectMany(x=>x.Commands))
                {
                    if (item.Delay > 0)
                        Thread.Sleep(item.Delay);
                    if (item.AutoStart && !m_processManager.IsRunning(item))
                    {
                        m_processManager.StartProcess(item);
                        config.IsUpdate = true;
                        Console.WriteLine($"{item.Name} {item.Exec} {item.Arguments} is run pid = {item.Pid}");
                    }
                    else if (!item.AutoStart)
                    {
                        if(m_processManager.StopProcess(item))
                            config.IsUpdate = true;

                        Console.WriteLine($"{item.Name} {item.Exec} {item.Arguments} is stop pid = {item.Pid}");
                    }
                }
                if (config.IsUpdate)
                    Config.Save(config);
            
                Thread.Sleep(config.Interval);
            }
           

            while (true) { 
                Config config = Config.Load();
                foreach (var item in config.Group.SelectMany(x => x.Commands))
                {
                    if (item.Delay > 0)
                        Thread.Sleep(item.Delay);
                    if (item.AutoStart)
                    {
                        if (!m_processManager.IsRunning(item))
                        {
                            if(item.RestartDelay > 0)
                            {
                                Thread.Sleep(item.RestartDelay);
                            }
                            else
                            {
                                Thread.Sleep(config.RestartDelay);
                            }
                            m_processManager.StartProcess(item);
                            config.IsUpdate = true;
                            Console.WriteLine($"{item.Name} {item.Exec} {item.Arguments} is restart pid = {item.Pid}");
                        }
                    }
                    else
                    {
                        if (m_processManager.StopProcess(item))
                            config.IsUpdate = true;
                        Console.WriteLine($"{item.Name} {item.Exec} {item.Arguments} is stop pid = {item.Pid}");
                    }

                }
                if (config.IsUpdate)
                    Config.Save(config);
                Thread.Sleep(config.Interval);
            }
        }

    }
}
