using System.Runtime.Serialization;
using Microsoft.VisualStudio.Extensibility.UI;

namespace JObjectVisualizer.Extension;

/// <summary>Read-only text view; its layout is in TextControl.xaml.</summary>
internal class TextControl(string text) : RemoteUserControl(new TextData { Text = text })
{
    [DataContract]
    private class TextData
    {
        [DataMember]
        public required string Text { get; init; }
    }
}
