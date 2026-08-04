using Godot;
using System;

public partial class ActionBox : HBoxContainer
{
    TextureRect _actionIcon;
    Label _actionName;

    public override void _Ready()
    {
        _actionIcon = GetNode<TextureRect>("ActionIcon");
        _actionName = GetNode<Label>("ActionName");
    }

    public void Setup(Texture2D actionIcon, string actionName)
    {
        _actionIcon.Texture = actionIcon;
        _actionName.Text = actionName;
    }

    public void Cleanup()
    {
        _actionIcon.Texture = null;
        _actionName.Text = "";
    }
}
