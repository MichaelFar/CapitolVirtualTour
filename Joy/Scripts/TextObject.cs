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

	public void PopulateText(){
		TextBillboard textbox = (GetParent() as LeftHandRef).textRef;
		textbox.DoReady(objectTitle, objectParagraphs, objectSubheading);
	}

	private void _on_picked_up_state_changed(){
		PopulateText();
	}

}
