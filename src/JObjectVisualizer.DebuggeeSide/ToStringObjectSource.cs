using System.IO;
using System.Text;
using Microsoft.VisualStudio.DebuggerVisualizers;

namespace JObjectVisualizer.DebuggeeSide
{
    /// <summary>
    /// Runs inside the debugged process and sends the object's ToString() as UTF-8.
    /// Calls the virtual method on purpose, so there is no reference to Newtonsoft.Json
    /// and any version the debugged process has loaded will work.
    /// </summary>
    public class ToStringObjectSource : VisualizerObjectSource
    {
        public override void GetData(object target, Stream outgoingData)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(target.ToString() ?? string.Empty);
            outgoingData.Write(bytes, 0, bytes.Length);
        }
    }
}
