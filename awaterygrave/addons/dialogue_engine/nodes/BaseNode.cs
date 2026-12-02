using Godot;
using Godot.Collections;

namespace AWateryGrave.addons.dialogue_engine;

[Tool]
public abstract partial class BaseNode : GraphNode
{
    public abstract string TypeId { get; }
    public virtual Dictionary SaveParameters() => new();
    public virtual void LoadParameters(Dictionary parameters) {}
}