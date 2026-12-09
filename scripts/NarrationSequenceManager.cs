using Godot;
using System;

public partial class NarrationSequenceManager : Node3D
{
	// Called when the node enters the scene tree for the first time.
	[Export]
	public AnimationPlayer animationPlayer;
	[Export]
	public AudioStreamPlayer3D audioPlayer;
	[Export]
	public AudioStreamPlayer musicLoop;
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public void PlayAudio()
	{
		audioPlayer.Play(0.0f);
	}
	public void StartNarration()
	{
		if(!animationPlayer.IsPlaying())
		{
			animationPlayer.Play("narration");	
			if(!audioPlayer.Playing)
			{
				audioPlayer.Play((float)animationPlayer.CurrentAnimationPosition);
			}
		}
		else
		{
			animationPlayer.Pause();
			audioPlayer.Stop();
		}
		
	}
}
