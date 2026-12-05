using Godot;
using System;
using System.Collections;
using System.Diagnostics;
public partial class TextBillboard : Node
{
	private PackedScene paragraphScene = GD.Load<PackedScene>("res://Joy/Scenes/paragraph.tscn");

	[Export]
	private LeftControllerReference controllerRef;
	XRController3D leftController;

	[Export]
	private string title;

	[Export]
	private Label headerLabel;

	[Export]
	private string[] paragraphs;
	[Export]
	private int[] subheading;

	[Export]
	private VBoxContainer vbox;

	[Export]
	private LabelSettings[] labelSet;

	[Export]
	private ScrollContainer scroll;

	[Export]
	private AnimationPlayer animation;
	private bool opened;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		DoReady();
	}

	private void DoReady()
	{
		opened = false;

		headerLabel.Text = title;

		for (int i = 0; i < paragraphs.Length; i++)
		{
			var labelNode = paragraphScene.Instantiate();
			Label newLabel = labelNode as Label;
			newLabel.Text = paragraphs[i];
			newLabel.LabelSettings = labelSet[subheading[i]];
			vbox.AddChild(newLabel);
		}

		leftController = controllerRef.controller;

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if(leftController.IsButtonPressed("Trigger click")){
			Debug.Print("Click");
			if(opened){
				animation.PlayBackwards("Shrink_Animation");
				opened = false;
			}
			else{
				animation.Play("Shrink_Animation");
				opened = true;
			}
		}

		if(opened){
			if(Input.IsKeyPressed(Key.Up)){
				scroll.ScrollVertical -= 2;
			}
			else if(Input.IsKeyPressed(Key.Down)){
				scroll.ScrollVertical += 2;
			}
		}

	}
}
