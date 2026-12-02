using Godot;
using Godot.Collections;

namespace AWateryGrave.addons.dialogue_engine;

[Tool, GlobalClass]
public partial class NodeData : Resource
{
    [Export] public string Name { get; set; } = "";
    [Export] public string Type { get; set; } = "";
    [Export] public Vector2 Pos { get; set; } = Vector2.Zero;
    [Export] public Dictionary Parameters { get; set; } = new Dictionary();
}