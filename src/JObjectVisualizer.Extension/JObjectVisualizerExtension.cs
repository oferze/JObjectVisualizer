using Microsoft.VisualStudio.Extensibility;

namespace JObjectVisualizer.Extension;

[VisualStudioContribution]
internal class JObjectVisualizerExtension : Microsoft.VisualStudio.Extensibility.Extension
{
    public override ExtensionConfiguration ExtensionConfiguration => new()
    {
        Metadata = new(
            id: "JObjectVisualizer.8f0c7f3e-5d0b-4c52-9a35-2b8a1f6f4d17",
            version: this.ExtensionAssemblyVersion,
            publisherName: "Ofer Zelig",
            displayName: "JObject Visualizer",
            description: "Debugger visualizer that shows the ToString() text of a Newtonsoft.Json.Linq.JObject.")
        {
            Icon = "icon.png",
            PreviewImage = "icon.png",
            License = "LICENSE.txt",
            Preview = false,
        },
    };
}
