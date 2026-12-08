using Godot;
using System;
using System.Collections;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
public partial class TextBillboard : Node
{
	private PackedScene paragraphScene = GD.Load<PackedScene>("res://Joy/Scenes/paragraph.tscn");

	[Export]
	public XRController3D leftController;

	[Export]
	public string title;

	[Export]
	private Label headerLabel;

	[Export]
	public string[] paragraphs;
	[Export]
	public int[] subheading;

	[Export]
	private VBoxContainer vbox;

	[Export]
	private LabelSettings[] labelSet;

	[Export]
	private ScrollContainer scroll;

	[Export]
	private AnimationPlayer animation;

	[Export]
	private Godot.Timer timer;

	private bool opened;
	private bool delay;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		DoReady();
	}

	private void DoReady()
	{
		opened = true;
		delay = false;

		headerLabel.Text = title;

		for (int i = 0; i < paragraphs.Length; i++)
		{
			var labelNode = paragraphScene.Instantiate();
			Label newLabel = labelNode as Label;
			newLabel.Text = paragraphs[i];
			newLabel.LabelSettings = labelSet[subheading[i]];
			vbox.AddChild(newLabel);
		}
	}


	public void DoReady(string title, string[] paragraphs, int[] subheading)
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
	}

	public void PutAway(){
		
	}

	private void StartDelay()
    {
        delay = true;
        timer.Start();
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if(leftController.IsButtonPressed("trigger_click") && !delay){
			StartDelay();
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
			if(leftController.IsButtonPressed("primary")){
				scroll.ScrollVertical -= (int)(leftController.GetVector2("primary").Y * 6);
			}
		}

	}
	

	private void _on_timer_timeout(){
		delay = false;
	}
}
