using Godot;
using Godot.Collections;

namespace AWateryGrave.addons.dialogue_engine;

[Tool, GlobalClass]
public partial class PortraitVariant : Resource
{
    public enum AnimationType
    {
        Continuous,
        TouchBack
    }

    [Export] public Texture2D Portrait { get; set; }
    private bool _useAnimation;

    [Export]
    public bool Animation
    {
        get => _useAnimation;
        set
        {
            _useAnimation = value;
            NotifyPropertyListChanged();
        }
    }

    [ExportGroup("Animation")]
    [Export] public Vector2I FrameSize { get; set; } = Vector2I.One;
    [Export(PropertyHint.Range, "1,24")] public int Frames { get; set; } = 1;
    [Export] public AnimationType Type { get; set; } = AnimationType.Continuous;

    public override void _ValidateProperty(Dictionary property)
    {
        if (!Animation)
        {
            var propertyName = property["name"].AsStringName();

            if (
                propertyName == PropertyName.FrameSize ||
                propertyName == PropertyName.Frames ||
                propertyName == PropertyName.Type
            )
            {
                property["usage"] = (long)PropertyUsageFlags.NoEditor;
            }
        }
    }
}