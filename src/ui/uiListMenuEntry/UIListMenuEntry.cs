using Godot;
using System;

public partial class UIListMenuEntry : Control
{
	[Export] protected Color defaultColor = new Color("#ffffff");
    [Export] protected Color choiceColor = new Color("#fbff00");
    [Export] protected Color disabledColor = new Color("#A9A9A9");

	protected TextureRect _background;

	protected TextureRect _icon;
	protected Label _text;

	protected bool enabled = false;

    bool highlighted = false;
	public bool Highlighted
	{
		get { return highlighted; }
		set
		{
			highlighted = value;
			if (highlighted)
			{
				_text.LabelSettings.FontColor = choiceColor;
			} else {
                if (enabled)
                {
                    _text.LabelSettings.FontColor = defaultColor;
                } else {
                    _text.LabelSettings.FontColor = disabledColor;
                }
			}
		}
	}

	public override void _Ready()
	{
		_background = GetNode<TextureRect>("Background");

		_icon = GetNode<TextureRect>("HBoxContainer/Icon");
		_text = GetNode<Label>("HBoxContainer/Text");
	}

	public void Setup(string text, TextureRect icon=null)
	{
		_text.Text = text;
		_icon = icon;
	}

	public bool IsEnabled() { return enabled; }

}
