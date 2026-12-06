using Godot;
using System;
public partial class TextBillboard : MeshInstance3D, IInteractable
{
	private PackedScene paragraphScene = GD.Load<PackedScene>("res://Joy/Scenes/paragraph.tscn");

	[Export]
	private string title;

	[Export]
	private string[] paragraphs;

	[Export]
	private VBoxContainer vbox;

	[Export]
	private LabelSettings[] labelSet;

	[Export]
	private ScrollContainer scroll;


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		var titleNode = paragraphScene.Instantiate();
		Label titleLabel = titleNode as Label;
		titleLabel.Text = title;
		titleLabel.LabelSettings = labelSet[1];
		vbox.AddChild(titleLabel);

		

		foreach(string lines in paragraphs){
			var labelNode = paragraphScene.Instantiate();
			Label newLabel = labelNode as Label;
			newLabel.Text = lines;
			newLabel.LabelSettings = labelSet[0];
			vbox.AddChild(newLabel);
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

    public void OnInteract(Node3D interaction_source)
    {
        scroll.ScrollVertical += 1;
    }

    public bool CanInteract()
    {
        return true;
    }

    public void SetCanInteract(bool new_value)
    {
    }

    public void OnRelease()
    {
         scroll.ScrollVertical = 0;
    }

    public void OnInteract(Node3D reparent_object, Node interaction_source)
    {
        scroll.ScrollVertical += 1;
    }

}
