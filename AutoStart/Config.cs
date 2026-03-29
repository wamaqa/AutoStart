using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;

namespace AutoStart
{

    public class Command
    {
        public required string Name { get; set; }
        public required string Exec { get; set; }
        public required string Arguments { get; set; }
        public bool AutoStart { get; set; } = true;
        public int Delay { get; set; } = 0;

        public int RestartDelay { get; set; } = 0;

        public int Pid { get;  set; }
        public string WorkingDirectory { get;  set; } = ".";
    }

    public class Config
    {
        public required List<Command> Commands { get; set; }
        public int Interval { get;  set; } = 1000;
        public int RestartDelay { get;  set; } = 10000;

        public static Config Load()
        {
            if(File.Exists("config.json") == false)
            {
                Config config = new Config()
                {
                    Commands =
                    [
                        new Command()
                        {
                            Name = "Example",
                            Exec = "notepad.exe",
                            Arguments = "",
                            AutoStart = true,
                            Delay = 0,
                            RestartDelay = 0
                        }
                    ],
                    Interval = 1000
                };
                Save(config);
            }
            var json = File.ReadAllText("config.json");
            return System.Text.Json.JsonSerializer.Deserialize<Config>(json) ?? new Config()
            {
                Commands = new List<Command>()
            };
        }

        public static void Save(Config config)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(config, new System.Text.Json.JsonSerializerOptions()
            {
                WriteIndented = true
            });
            File.WriteAllText("config.json", json);
        }
    }
}
