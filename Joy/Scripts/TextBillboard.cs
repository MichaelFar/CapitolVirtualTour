using Godot;
using System;
using System.Collections;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
public partial class TextBillboard : Marker3D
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
		Hide();
		TextSingleton.Instance.textBillboard = this;
	}

	public void DoReady(string title, string[] paragraphs, int[] subheading)
	{
		Show();
		opened = false;

		headerLabel.Text = title;
		foreach(Node i in vbox.GetChildren())
		{
			Label potential_label = i as Label;
			if(potential_label != null)
			{
				potential_label.QueueFree();
			}
		}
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
		animation.PlayBackwards("Shrink_Animation");
		opened = false;
		Hide();
	}

	private void StartDelay()
    {
        delay = true;
        timer.Start();
    }

	int counter = 0;
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	
		if(leftController == null || Visible == false){
		}
		else{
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

	}
	

	private void _on_timer_timeout(){
		delay = false;
	}
}
