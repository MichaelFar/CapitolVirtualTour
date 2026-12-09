using Godot;
using System;


public partial class CaptionController : Sprite3D
{
	// Called when the node enters the scene tree for the first time.
	[Export]public String[] captionLines;
	[Export]private Label captionLabel;
	private int captionIndex = 0;
	private bool hasDisplayed = false;
    public override void _Ready()
    {
        base._Ready();
		//captionLabel.Text = captionLines[0];
    }

	
	public void NextCaption()
	{
		captionIndex ++;
		captionLabel.Text = captionLines[captionIndex];
	}
	public void StartDisplayCaptions()
	{
		if (!hasDisplayed)
		{
			captionLabel.Text = captionLines[0];
			hasDisplayed = true;
		}
		
	}
}
