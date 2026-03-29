using AutoStart;

AutoStartManager autoStartManager = new AutoStartManager();
try
{
    autoStartManager.StartMonitoring();

}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}
