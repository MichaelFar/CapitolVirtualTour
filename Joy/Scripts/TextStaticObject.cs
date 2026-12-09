using Godot;
using System;
using System.Threading.Tasks;

public partial class TextStaticObject : Marker3D
{


	[Export]
	private string objectTitle;
	[Export]
	private string[] objectParagraphs;
	[Export]
	private int[] objectSubheading;

	[Export]
	private StaticInteract interactScript;

	private async Task InteractedWith(){
		TextSingleton.Instance.textBillboard.DoReady(objectTitle, objectParagraphs, objectSubheading);
	}
}
