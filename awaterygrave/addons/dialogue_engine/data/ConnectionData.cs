using Godot;

namespace AWateryGrave.addons.dialogue_engine;

[Tool, GlobalClass]
public partial class ConnectionData : Resource
{
    [Export] public string FromNode { get; set; } = "";
    [Export] public string ToNode { get; set; } = "";
    [Export] public int FromPort { get; set; } = -1;
    [Export] public int ToPort { get; set; } = -1;
}