using System.Diagnostics;
using System.IO;
using System.Text;
using JObjectVisualizer;
using JObjectVisualizer.DebuggeeSide;
using Microsoft.VisualStudio.DebuggerVisualizers;

[assembly: DebuggerVisualizer(
    typeof(JObjectDialogVisualizer),
    typeof(ToStringObjectSource),
    TargetTypeName = "Newtonsoft.Json.Linq.JObject, Newtonsoft.Json",
    Description = "JObject Visualizer")]

namespace JObjectVisualizer
{
    /// <summary>Runs inside Visual Studio and shows the text sent by <see cref="ToStringObjectSource"/>.</summary>
    public class JObjectDialogVisualizer : DialogDebuggerVisualizer
    {
        // The Legacy (BinaryFormatter) policy is rejected by current Visual Studio versions.
        public JObjectDialogVisualizer() : base(FormatterPolicy.Json)
        {
        }

        protected override void Show(IDialogVisualizerService windowService, IVisualizerObjectProvider objectProvider)
        {
            string text;
            using (var reader = new StreamReader(objectProvider.GetData(), Encoding.UTF8))
            {
                text = reader.ReadToEnd();
            }

            using (var form = new TextForm(text))
            {
                windowService.ShowDialog(form);
            }
        }
    }
}
