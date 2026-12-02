using System;
using System.Linq;
using Godot;
using Godot.Collections;

namespace AWateryGrave.addons.dialogue_engine;

[Tool]
public partial class GraphEditor : GraphEdit
{
    private static readonly System.Collections.Generic.Dictionary<string, Func<BaseNode>> NodeRegistry = new()
    {
        ["Decision"] = () => new DecisionNode(),
        ["Dialogue"] = () => new DialogueNode()
    };

    public DialogueData Current { get; private set; }

    private PopupMenu _menu;
    private Vector2 _menuPos;

    public override void _Ready()
    {
        CustomMinimumSize = new Vector2(0, 300);
        RightDisconnects = true;
        MinimapEnabled = true;
        AddValidConnectionType(0, 0);

        ConnectionRequest += (from, fromPort, to, toPort) => ConnectNode(from, (int)fromPort, to, (int)toPort);
        DisconnectionRequest += (from, fromPort, to, toPort) => DisconnectNode(from, (int)fromPort, to, (int)toPort);
        DeleteNodesRequest += _OnDeleteNodes;
        PopupRequest += _OnPopup;

        var saveBtn = new Button { Text = "Save" };
        saveBtn.Pressed += Save;
        GetMenuHBox().AddChild(saveBtn);

        _menu = new PopupMenu();
        _menu.IdPressed += _OnMenuIdPressed;
        AddChild(_menu);
    }

    private void _OnPopup(Vector2 pos)
    {
        _menuPos = pos;

        _menu.Clear();

        var keys = NodeRegistry.Keys.ToList();
        for (int i = 0; i < keys.Count; i++)
        {
            _menu.AddItem(keys[i], i);
        }

        var selected = GetChildren().OfType<GraphNode>().Where(n => n.Selected).ToList();
        if (selected.Count > 0)
        {
            _menu.AddSeparator();
            _menu.AddItem(selected.Count == 1 ? "Delete" : $"Delete {selected.Count}", DeleteId);
        }

        _menu.PopupOnParent(new Rect2I((Vector2I)GetGlobalMousePosition(), Vector2I.Zero));
    }

    private void _OnDeleteNodes(Array<StringName> names)
    {
        var nodes = names
            .Select(n => GetNodeOrNull<GraphNode>(n.ToString()))
            .Where(n => n != null);
        foreach (var node in nodes.ToList())
        {
            foreach (var c in GetConnectionList())
            {
                var from = c["from_node"].AsStringName();
                var to = c["to_node"].AsStringName();
                if (from == node.Name || to == node.Name)
                    DisconnectNode(from, c["from_port"].AsInt32(), to, c["to_port"].AsInt32());
            }

            RemoveChild(node);
            node.QueueFree();
        }
    }

    private const int DeleteId = 10000;
    private void _OnMenuIdPressed(long id)
    {
        if (id == DeleteId)
        {
            var selectedNodes = GetChildren().OfType<GraphNode>().Where(n => n.Selected).ToList();
            foreach (var node in selectedNodes.ToList())
            {
                // Drop every wire attached to this node first
                foreach (var c in GetConnectionList())
                {
                    var from = c["from_node"].AsStringName();
                    var to = c["to_node"].AsStringName();
                    if (from == node.Name || to == node.Name)
                        DisconnectNode(from, c["from_port"].AsInt32(), to, c["to_port"].AsInt32());
                }

                RemoveChild(node);
                node.QueueFree();
            }
        }
        else
        {
            _AddGraphNode(NodeRegistry.Keys.ElementAt((int)id), _menuPos);
        }
    }

    private void _AddGraphNode(string nodeType, Vector2 pos)
    {
        if (Current == null) return;
        var node = NodeRegistry[nodeType]();
        node.Name = $"{nodeType}_{GD.Randi() % 100000}";
        node.PositionOffset = (pos + ScrollOffset) / Zoom;
        AddChild(node);
    }

    public void Load(DialogueData data)
    {
        Current = data;

        ClearConnections();
        foreach (var child in GetChildren())
        {
            if (child is GraphNode)
            {
                RemoveChild(child);
                child.QueueFree();
            }
        }

        if (data == null) return;

        foreach (var uncheckedNode in data.Nodes)
        {
            if (!NodeRegistry.TryGetValue(uncheckedNode.Type, out var factory))
            {
                continue;
            }

            var node = factory();
            node.Name = uncheckedNode.Name;
            node.PositionOffset = uncheckedNode.Pos;
            AddChild(node);
            node.LoadParameters(uncheckedNode.Parameters);
        }

        foreach (var c in data.Connections)
        {
            ConnectNode(c.FromNode, c.FromPort, c.ToNode, c.ToPort);
        }
    }

    public void Save()
    {
        if (Current == null) return;

        Current.Nodes.Clear();
        Current.Connections.Clear();

        foreach (var child in GetChildren())
        {
            if (child is BaseNode node)
            {
                Current.Nodes.Add(new NodeData
                {
                    Name = node.Name,
                    Type = node.TypeId,
                    Pos = node.PositionOffset,
                    Parameters = node.SaveParameters()
                });
            }
        }

        foreach (var c in GetConnectionList())
        {
            Current.Connections.Add(new ConnectionData
            {
                FromNode = c["from_node"].AsString(),
                FromPort =  c["from_port"].AsInt32(),
                ToNode = c["to_node"].AsString(),
                ToPort = c["to_port"].AsInt32()
            });
        }

        bool isFile = !string.IsNullOrEmpty(Current.ResourcePath) && !Current.ResourcePath.Contains("::");
        if (isFile)
        {
            ResourceSaver.Save(Current);
        }
        else
        {
            EditorInterface.Singleton.MarkSceneAsUnsaved();
        }

        Current.EmitChanged();
    }

}