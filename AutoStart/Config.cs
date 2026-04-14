using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;
using System.Text.Json.Serialization;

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

    public class CommandGroup
    {
        public string Name { get; set; } = "Default";
        public required List<Command> Commands { get; set; }
        
    }

    public class Config
    {
        [JsonIgnore]
        public bool IsUpdate { get; set; } = false;

        private static System.Text.Json.JsonSerializerOptions _jsonSerializerOptions = new()
        {
            WriteIndented = true
        };
        public int Interval { get;  set; } = 1000;
        public int RestartDelay { get;  set; } = 10000;

        public required List<CommandGroup> Group { get; set; }

        public static Config Load()
        {
            if(File.Exists("config.json") == false)
            {
                Config config = new()
                {
                    Group =
                    [
                        new CommandGroup()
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
                                    RestartDelay = 0,
                                    Pid = 0,
                                    WorkingDirectory = "."
                                }
                            ]
                        }
                    ],
                    Interval = 1000
                };
                Save(config);
            }
            var json = File.ReadAllText("config.json");
            return System.Text.Json.JsonSerializer.Deserialize<Config>(json) ?? new Config()
            {
                Group = []
            };
        }

        public static void Save(Config config)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(config, _jsonSerializerOptions);
            if(string.IsNullOrWhiteSpace(json))
            {
                Console.WriteLine($"save is error json is null or white space ");
                return;
            }
            File.WriteAllText("config.json", json);
        }
    }
}
