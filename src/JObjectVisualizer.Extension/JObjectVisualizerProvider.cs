using System.Buffers;
using System.Text;
using Microsoft.VisualStudio.Extensibility;
using Microsoft.VisualStudio.Extensibility.DebuggerVisualizers;
using Microsoft.VisualStudio.RpcContracts.RemoteUI;

namespace JObjectVisualizer.Extension;

[VisualStudioContribution]
internal class JObjectVisualizerProvider : DebuggerVisualizerProvider
{
    // Visual Studio fails to open the visualizer if these names leave out the version.
    public override DebuggerVisualizerProviderConfiguration DebuggerVisualizerProviderConfiguration => new(
        new VisualizerTargetType("%JObjectVisualizer.DisplayName%", "Newtonsoft.Json.Linq.JObject, Newtonsoft.Json, Version=13.0.0.0, Culture=neutral, PublicKeyToken=30ad4fe6b2a6aeed"))
    {
        VisualizerObjectSourceType = new("JObjectVisualizer.DebuggeeSide.ToStringObjectSource, JObjectVisualizer.DebuggeeSide, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null"),
    };

    public override async Task<IRemoteUserControl> CreateVisualizerAsync(VisualizerTarget visualizerTarget, CancellationToken cancellationToken)
    {
        // The object source writes plain UTF-8, not JSON-encoded data, so read the raw bytes.
        ReadOnlySequence<byte>? data = await visualizerTarget.ObjectSource.RequestDataAsync(
            (ReadOnlySequence<byte>?)null, cancellationToken);

        return new TextControl(data is { } bytes ? Encoding.UTF8.GetString(bytes) : string.Empty);
    }
}
