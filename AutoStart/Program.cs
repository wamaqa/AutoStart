using AutoStart;

using System.Diagnostics;

if (args != null && args.Length > 0)
{
    var cmd = args[0];
    switch (cmd)
    {
        case "kill":
            {
                if (args.Length > 1 && !string.IsNullOrEmpty(args[1]))
                {
                    if (args[1].Equals("all", StringComparison.InvariantCultureIgnoreCase))
                    {
                        new ProcessManager().StopAllProcesses([.. Config.Load().Group.SelectMany(x => x.Commands)]);
                    }
                    else if (args[1].Equals("name", StringComparison.InvariantCultureIgnoreCase))
                    {
                        if (args.Length > 2 && !string.IsNullOrEmpty(args[2]))
                        {
                            foreach (var item in Process.GetProcesses())
                            {
                                if(item.ProcessName.Equals(args[2], StringComparison.InvariantCultureIgnoreCase))
                                {
                                    try
                                    {
                                        new ProcessManager().StopProcess(item.Id);
                                        Console.WriteLine($"Process with name {args[2]} and PID {item.Id} has been killed.");
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine(ex);
                                    }
                                }
                            }
                        }
                        while (true)
                        {
                            foreach (var item in Process.GetProcesses())
                            {
                                try
                                {
                                    Console.WriteLine($"{item.Id:06} {item.ProcessName}");
                                }
                                catch (Exception ex)
                                {

                                }
                            }
                            Console.WriteLine("Enter PID to kill or 'quit' to exit:");
                            var id = Console.ReadLine();
                            if (int.TryParse(id, out int pid))
                            {
                                try
                                {
                                    new ProcessManager().StopProcess(pid);
                                    Console.WriteLine($"Process with PID {pid} has been killed.");
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine(ex);
                                }
                            }
                            else if(id == "quit")
                            {
                                break;
                            }
                        }
                    }
                    if (args.Length > 2 && !string.IsNullOrEmpty(args[2]))
                    {
                        if (args[1].Equals("group", StringComparison.InvariantCultureIgnoreCase))
                        {
                            var group = Config.Load().Group.FirstOrDefault(x => x.Name.Equals(args[2], StringComparison.InvariantCultureIgnoreCase));
                            if (group != null)
                            {
                                new ProcessManager().StopAllProcesses(group.Commands);
                            }
                        }
                        else if (args[1].Equals("cmd", StringComparison.InvariantCultureIgnoreCase))
                        {
                            var cmdToKill = Config.Load().Group.SelectMany(x => x.Commands).FirstOrDefault(x => x.Name.Equals(args[2], StringComparison.InvariantCultureIgnoreCase));
                            if (cmdToKill != null)
                            {
                                new ProcessManager().StopProcess(cmdToKill);
                            }
                        }
                        else if (args[1].Equals("pid", StringComparison.InvariantCultureIgnoreCase))
                        {
                            if (int.TryParse(args[2], out int pid))
                            {
                                new ProcessManager().StopProcess(pid);
                            }
                        }
                        
                    }

                }
            }
            break;
        case "list":
            {
                foreach (var item in Config.Load().Group)
                {
                    foreach (var command in item.Commands)
                    {
                        Console.WriteLine($"group:{item.Name} name:{command.Name} {command.Exec} {command.Arguments} pid={command.Pid} AutoStart={command.AutoStart}");
                    }
                }
            }
            break;
        default:
            Console.WriteLine("kill [all/group/cmd/pid] [name/pid]");
            Console.WriteLine("list");
            break;
    }
    return;
}

AutoStartManager autoStartManager = new AutoStartManager();
try
{
    autoStartManager.StartMonitoring();

}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}
