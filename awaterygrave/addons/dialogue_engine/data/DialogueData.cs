using Godot;
using Godot.Collections;

namespace AWateryGrave.addons.dialogue_engine;

[Tool, GlobalClass]
public partial class DialogueData : Resource
{
    [Export] public Array<NodeData> Nodes { get; set; } = new();
    [Export] public Array<ConnectionData> Connections { get; set; } = new();
}