using Godot;

namespace AWateryGrave.addons.dialogue_engine;

[Tool]
public partial class TabHolder : TabContainer
{
    public GraphEditor NodeEditor { get; private set; }
    public DialogueData CurrentDialogueData { get; private set; }

    public BoxStyleViewer BoxStyleViewer { get; private set; }
    public DialogueBoxStyle CurrentDialogueBoxStyle { get; private set; }

    public override void _Ready()
    {
        CustomMinimumSize = new Vector2(0, 300);

        foreach (var c in GetChildren())
        {
            RemoveChild(c);
            c.QueueFree();
        }

        NodeEditor = new GraphEditor { Name = "Dialogue Editor" };
        AddChild(NodeEditor);

        BoxStyleViewer = new BoxStyleViewer { Name = "Box Style Editor" };
        AddChild(BoxStyleViewer);

        SetTabTitle(0, "Dialogue Editor");
        SetTabTitle(1, "Box Style Editor");

        TabChanged += _OnTabChanged;
    }

    private void _OnTabChanged(long tab)
    {
        switch (tab)
        {
            case 0:
                NodeEditor.Load(CurrentDialogueData);
                break;
            case 1:
                NodeEditor.Save();
                BoxStyleViewer.Load(CurrentDialogueBoxStyle);
                break;
        }
    }
}