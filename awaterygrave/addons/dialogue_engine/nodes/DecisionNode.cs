using System.Collections.Generic;
using System.Linq;
using Godot;
using Godot.Collections;

namespace AWateryGrave.addons.dialogue_engine;

[Tool]
public partial class DecisionNode : BaseNode
{
    public override string TypeId => "Decision";

    private readonly List<string> _outputs = new();

    public override void _Ready()
    {
        Title = "Decision";

        var addBtn = new Button {Name = "AddBtn", Text = "+", TooltipText = "Add Decision"};
        addBtn.Pressed += () =>
        {
            _outputs.Add($"Decision {_outputs.Count + 1}");
            _Rebuild();
        };
        GetTitlebarHBox().AddChild(addBtn);

        _outputs.Add("Decision 1");
        _Rebuild();
    }

    private void _Rebuild()
    {
        int oldCount = GetChildren().Count(c => c is Control);
        foreach (var child in GetChildren())
        {
            RemoveChild(child);
            child.QueueFree();
        }

        for (int i = 0; i < oldCount; i++)
        {
            SetSlot(i, false, 0, Colors.White, false, 0, Colors.White);
        }

        AddChild(new Label {Text = "In"});
        SetSlot(0, true, 0, Colors.White, false, 0, Colors.White);

        for (int i = 0; i < _outputs.Count; i++)
        {
            int index = i;
            var row = new HBoxContainer();
            var name = new LineEdit
            {
                Text = _outputs[index],
                SizeFlagsHorizontal = SizeFlags.ExpandFill,
                CustomMinimumSize = new Vector2(100, 0),
                CustomMaximumSize = new Vector2(200, 1000)
            };
            name.TextChanged += t => _outputs[index] = t;

            var removeBtn = new Button {Text = "-", TooltipText = "Remove Decision"};
            removeBtn.Pressed += () => _RemoveOutput(index);

            row.AddChild(name);
            row.AddChild(removeBtn);
            AddChild(row);

            SetSlot(index+1, false, 0, Colors.White, true, 0, Colors.OrangeRed);
        }

        Size = new Vector2(Size.X, 0);
    }

    private void _RemoveOutput(int index)
    {
        if (_outputs.Count <= 1) return;

        var graph = GetParentOrNull<GraphEditor>();
        var reconnect = new List<(StringName to, int toPort, int fromPort)>();

        if (graph != null)
        {
            foreach (var c in graph.GetConnectionList())
            {
                if (c["from_node"].AsStringName() != Name) continue;

                int fromPort = c["from_port"].AsInt32();
                var to = c["to_node"].AsStringName();
                int toPort = c["to_port"].AsInt32();

                if (fromPort < index) continue;

                graph.DisconnectNode(Name, fromPort, to, toPort);
                if (fromPort > index)
                {
                    reconnect.Add((to, toPort, fromPort -1));
                }
            }
        }

        _outputs.RemoveAt(index);
        _Rebuild();

        if (graph != null)
        {
            foreach (var r in reconnect)
            {
                graph.ConnectNode(Name, r.fromPort, r.to, r.toPort);
            }
        }
    }

    public override Dictionary SaveParameters() => new()
    {
        ["outputs"] = new Array<string>(_outputs)
    };

    public override void LoadParameters(Dictionary parameters)
    {
        if (!parameters.ContainsKey("outputs")) return;

        _outputs.Clear();
        _outputs.AddRange(parameters["outputs"].AsGodotArray<string>());
        if (_outputs.Count == 0) _outputs.Add("Output 1");
        _Rebuild();
    }
}