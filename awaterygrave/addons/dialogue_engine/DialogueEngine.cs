#if TOOLS
using Godot;
using System;
using AWateryGrave.addons.dialogue_engine;

[Tool]
public partial class DialogueEngine : EditorPlugin
{
	private TabHolder _holder;

	public override void _EnterTree()
	{
		_holder = new TabHolder {Name = "DialogueEngineEditors"};
		AddControlToBottomPanel(_holder, "Dialogue Engine");
	}

	public override void _ExitTree()
	{
		RemoveControlFromBottomPanel(_holder);
		_holder.QueueFree();
	}

	public override bool _Handles(GodotObject @object)
	{
		return @object is DialogueData or DialogueBoxStyle;
	}

	public override void _Edit(GodotObject @object)
	{
		switch (@object)
		{
			case DialogueData data:
				_holder.NodeEditor.Load(data);
				break;
			case DialogueBoxStyle style:
				_holder.BoxStyleViewer.Load(style);
				break;
		}
	}

	public override void _MakeVisible(bool visible)
	{
		if (visible)
		{
			MakeBottomPanelItemVisible(_holder);
		}
	}

	public override void _SaveExternalData()
	{
		_holder.NodeEditor.Save();
	}
}
#endif
