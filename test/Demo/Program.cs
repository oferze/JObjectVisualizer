using System.Diagnostics;
using Newtonsoft.Json.Linq;

// Run under the debugger (F5), then use the magnifying glass on "obj" to try the visualizer.
internal static class Program
{
    private static void Main()
    {
        JObject obj = JObject.Parse(
            @"{ ""name"": ""石家庄 שלום"", ""price"": 12.50, ""tags"": [""a"", ""b""], ""nested"": { ""on"": true, ""none"": null } }");

        Debugger.Break();
        System.Console.WriteLine(obj.ToString());
    }
}
