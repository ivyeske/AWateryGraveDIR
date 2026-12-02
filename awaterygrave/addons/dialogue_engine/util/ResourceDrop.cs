using System;
using System.IO;
using Godot;

namespace AWateryGrave.addons.dialogue_engine.util;

//TODO: maybe move this into a util plugin? Idk
public class ResourceDrop<T> where T : Resource
{
    public event Action<T> Dropped;

    private readonly Button _btn;
    private T _resource;

    public ResourceDrop(Vector2? minSize = null)
    {
        _btn = new Button
        {
            CustomMinimumSize = minSize ?? new Vector2(140, 50),
            MouseFilter = Control.MouseFilterEnum.Stop,
            ClipText = false,
            Alignment = HorizontalAlignment.Center
        };
        _btn.Pressed += () => Set(null);

        _btn.SetDragForwarding(
            default,
            Callable.From<Vector2, Variant, bool>(_CanDrop),
            Callable.From<Vector2, Variant>(_Drop)
            );
        Set(null);
    }

    public static implicit operator Control(ResourceDrop<T> d) => d._btn;

    public void Set(T res)
    {
        _resource = res;

        _btn.Text = res == null ? $"Drop {typeof(T).Name} here" : $"{res.GetType().Name}\n{Path.GetFileName(res.ResourcePath)}";
        _btn.Disabled = res == null;
    }

    public T Get() => _resource;

    public string GetPath() => Get() != null ? Get().ResourcePath : "";

    private bool _CanDrop(Vector2 at, Variant data) => _GenericFromData(data) != null;

    private void _Drop(Vector2 at, Variant data)
    {
        var res = _GenericFromData(data);

        if (res != null)
        {
            Set(res);
            Dropped?.Invoke(res);
        }
    }

    private static T _GenericFromData(Variant data)
    {
        if (data.VariantType != Variant.Type.Dictionary) return null;
        var dict = data.AsGodotDictionary();
        if (!dict.ContainsKey("type")) return null;

        switch (dict["type"].AsString())
        {
            case "files":
                foreach (var path in dict["files"].AsStringArray())
                {
                    if (!ResourceLoader.Exists(path)) continue;
                    if (ResourceLoader.Load(path) is T t) return t; // the generic check
                }
                return null;

            case "resource":
                return dict["resource"].As<Resource>() as T;
        }
        return null;
    }
}