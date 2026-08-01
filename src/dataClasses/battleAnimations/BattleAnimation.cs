using Godot;
using System;

public partial class BattleAnimation : Node2D
{
	AnimationPlayer _animationPlayer;

	public override void _Ready()
	{
		_animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
	}

	public void StartAnimation()
	{
		_animationPlayer.Play("play");
	}
}
