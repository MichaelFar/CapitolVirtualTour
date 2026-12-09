using Godot;
using System;
public partial class TextObject : Node3D
{

	[Export]
	private string objectTitle;
	[Export]
	private string[] objectParagraphs;
	[Export]
	private int[] objectSubheading;

	[Export]
	private Pickup itemScript;


    private void SendPickupData(bool pickedup){
		if(itemScript.GetIsPickedUp()){
			GD.Print("Billboard is active");
			TextSingleton.Instance.textBillboard.DoReady(objectTitle, objectParagraphs, objectSubheading);
		}
		else{
			GD.Print("No billboard");
			TextSingleton.Instance.textBillboard.PutAway();
		}
		
	}
}
