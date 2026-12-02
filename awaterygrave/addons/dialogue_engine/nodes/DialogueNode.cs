using AWateryGrave.addons.dialogue_engine.util;
using Godot;
using Godot.Collections;

namespace AWateryGrave.addons.dialogue_engine;

[Tool]
public partial class DialogueNode : BaseNode
{
    public override string TypeId => "Dialogue";

    private readonly ResourceDrop<DialogueBoxStyle> _boxStyle = new();

    private string _dialogueBoxTexturePath = "";

    public override void _Ready()
    {
        Title = "Dialogue";

        AddChild(new Label {Text = "In"});
        AddChild(_boxStyle);

        SetSlot(0, true, 0, Colors.White, true, 0, Colors.OrangeRed);
    }

    public override Dictionary SaveParameters()
    {
        return new()
        {
            ["dialogue_style"] = _boxStyle.GetPath()
        };
    }

    public override void LoadParameters(Dictionary parameters)
    {
        if (!parameters.ContainsKey("dialogue_style")) return;

        var path = parameters["dialogue_style"].AsString();
        if (string.IsNullOrEmpty(path)) return;

        if (ResourceLoader.Exists(path))
            _boxStyle.Set(ResourceLoader.Load<DialogueBoxStyle>(path));
        else
            GD.PushWarning($"Resource not found: {path}");
    }
}