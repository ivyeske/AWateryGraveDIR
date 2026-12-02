using Godot;
using Godot.Collections;

namespace AWateryGrave.addons.dialogue_engine;

[Tool, GlobalClass]
public partial class DialogueBoxStyle : Resource
{
    [ExportGroup("Text Box")]
    [Export] public Texture2D BoxTexture { get; set; }
    [Export] public Rect2 BoxBounds { get; set; }
    [Export] public Font BoxFont { get; set; }

    [ExportGroup("Portrait")]
    [Export] public Vector2 PortraitPosition { get; set; } = Vector2.Zero;
    [Export] public Vector2I PortraitSize { get; set; } = Vector2I.One;
    [Export] public Dictionary<string, PortraitVariant> Portraits { get; set; } = new();
}