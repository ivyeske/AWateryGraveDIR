using System;
using System.Linq;
using Godot;

namespace AWateryGrave.addons.dialogue_engine;

[Tool]
public partial class BoxStyleViewer : Control
{
    private TextureRect _box = new();
    private TextureRect _portrait = new();
    private Label _text = new();

    private OptionButton _dropdown = new();

    private DialogueBoxStyle _current;
    private string _selectedPortrait;

    private double _frameTime;

    public override void _Ready()
    {
        Scale = new Vector2(0.5f, 0.5f);
        CustomMinimumSize = new Vector2(0, 300);

        AddChild(_box);
        _box.SetAnchorsPreset(LayoutPreset.Center);
        _box.ExpandMode = TextureRect.ExpandModeEnum.KeepSize;

        _portrait.ShowBehindParent = true;
        _portrait.Texture = new AtlasTexture();
        _box.AddChild(_portrait);

        _dropdown.ItemSelected += idx =>
        {
            _selectedPortrait = _dropdown.GetItemText((int)idx);
            _Update();
            _dropdown.Select((int)idx);
        };
        _dropdown.Scale = new Vector2(2f, 2f);
        AddChild(_dropdown);
    }

    private int _animationDirection = 1;
    private const double Fps = 12;

    public override void _Process(double delta)
    {
        if (_current == null || !_current.Portraits[_selectedPortrait].Animation) return;

        var portraitVariant = _current.Portraits[_selectedPortrait];
        var frames = portraitVariant.Frames;
        var animationTime = frames / Fps;
        _frameTime += delta*_animationDirection;
        _frameTime = Math.Clamp(_frameTime, 0, animationTime);

        var frame = (int) Math.Round(ClampedMap(_frameTime, 0, animationTime, 0, frames-1));

        var imageSize = portraitVariant.Portrait.GetSize();
        var size = portraitVariant.FrameSize;
        var columns = FloorDiv((int)imageSize.X, size.X);

        var region = new Rect2(
            (frame % columns) * size.X,
            (frame / columns) * size.Y,
            size
        );
        ((AtlasTexture)_portrait.Texture).SetRegion(region);

        switch (portraitVariant.Type)
        {
            case PortraitVariant.AnimationType.TouchBack:
                if (_frameTime == 0 || _frameTime >= animationTime)
                {
                    _animationDirection *= -1;
                }

                break;
            case PortraitVariant.AnimationType.Continuous:
                _animationDirection = 1;
                if (_frameTime >= animationTime)
                {
                    _frameTime = 0;
                }

                break;
        }
    }

    double ClampedMap(double value, double originalMin, double originalMax, double min, double max)
    {
        return Math.Clamp(min + (value - originalMin) / (originalMax - originalMin) * (max - min), min, max);
    }

    int FloorDiv(int a, int b)
    {
        int q = a / b;
        int r = a % b;

        if (r != 0 && (a ^ b) < 0)
        {
            q--;
        }
        return q;
    }

    public void Load(DialogueBoxStyle boxStyle)
    {
        if (_current != null)
        {
            _current.Changed -= _Update;
        }

        _current = boxStyle;
        _current.Changed += _Update;

        _selectedPortrait = _current.Portraits.First().Key;
        _Update();
    }

    private void _Update()
    {
        _box.Texture = _current.BoxTexture;

        var portrait = _current.Portraits[_selectedPortrait];
        _portrait.Texture = portrait.Animation ? new AtlasTexture() : portrait.Portrait;

        if (portrait.Animation)
        {
            var atlasTex = (AtlasTexture)_portrait.Texture;
            atlasTex.SetAtlas(portrait.Portrait);
            atlasTex.SetRegion(new Rect2(0, 0, portrait.FrameSize));
        }

        _portrait.Position = _current.PortraitPosition;
        _portrait.CustomMaximumSize = _current.PortraitSize;

        _dropdown.Clear();
        foreach (var entry in _current.Portraits.Keys)
        {
            _dropdown.AddItem(entry);
        }
    }
}