using System.Diagnostics;

Console.WriteLine("Yo, we're searching for wifi networks.. \n");
Thread.Sleep(3000);
var process = new Process();   
process.StartInfo.FileName = "/System/Library/PrivateFrameworks/Apple80211.framework/Versions/Current/Resources/airport";
process.StartInfo.Arguments = "-s";
process.StartInfo.RedirectStandardOutput = true;
process.StartInfo.UseShellExecute = false;
process.Start();
string output = process.StandardOutput.ReadToEnd();
process.WaitForExit();
Console.WriteLine("Here are the wifi networks we found: " + output);
Console.WriteLine("Press any key to exit...");
Console.ReadKey();