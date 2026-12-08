using Godot;
using System;

public partial class TextObject : Pickup
{

	[Export]
	private string objectTitle;
	[Export]
	private string[] objectParagraphs;
	[Export]
	private int[] objectSubheading;

	//Give it all of the text inputs, make it spawn the text box, and sent the data to the text box

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	public void PopulateText(){
		TextBillboard textbox = (GetParent() as LeftHandRef).textRef;
		textbox.DoReady(objectTitle, objectParagraphs, objectSubheading);
	}

	private void _on_picked_up_state_changed(){
		PopulateText();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
