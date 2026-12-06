using Godot;
using System;

public partial class StaticInteract : MeshInstance3D, IInteractable
{
	// Called when the node enters the scene tree for the first time.
	private bool canInteract = true;
	[Signal]
	public delegate void ObjectInteractedWithEventHandler();
	private XRController3D hand;

	private bool isHovering = false;
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if(hand != null)
		{
			if(!hand.IsButtonPressed("trigger_click") && isHovering)
			{

				hand = null;
				EmitSignal(SignalName.ObjectInteractedWith);
			}
		}
	}

    public void OnInteract(Node3D reparent_object, Node interaction_source)
    {
        hand = (interaction_source as HoverChecker).hand;
    }

    public bool CanInteract()
    {
        return true;
    }

    public void SetCanInteract(bool new_value)
    {
        canInteract = new_value;
    }

    public void OnRelease()
    {
       // EmitSignal(SignalName.ObjectInteractedWith);
		
    }
	public void SetIsHoveringTrue(Node interaction_source)
	{
		isHovering = true;
	}
	public void SetIsHoveringFalse()
	{
		isHovering = false;
	}

}
