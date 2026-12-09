using Godot;
using System;

public partial class Pickup : RigidBody3D, IInteractable
{
	// Called when the node enters the scene tree for the first time.

	private bool isPickedUp = false;
	[Signal]public delegate void PickedUpStateChangedEventHandler(bool is_picked_up);
	[Signal]public delegate void CollidedWithSomethingEventHandler(float from);
	private ShapeCast3D presentShapeCast;

	private HoverChecker hoverChecker;
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

    public void OnInteract(Node3D reparent_object,Node interaction_source)
    {
		//Node3D interaction_source_check = interaction_source;
		HoverChecker hover_checker = interaction_source as HoverChecker;
		/*
		if(presentShapeCast != null)
		{
			interaction_source_check = presentShapeCast;
		}
		*/
		if(hover_checker != null)
		{
			
			if(hover_checker.GetIsHolding())
			{
				return;
			}
			
			
			hover_checker.SetIsHolding(true);
			//PickedUpStateChanged += hover_checker.SetIsHolding;
			hoverChecker = hover_checker;
			
		}
		/*
		if(hoverChecker == null)
		{
			return;
		}
		*/

		Reparent(reparent_object);
		GlobalPosition = reparent_object.GlobalPosition;
		Freeze = true;
		SetCanInteract(false);
		GD.Print("Picking up object");
		
		
    }

	public bool GetIsPickedUp(){
		return isPickedUp;
	}

    public bool CanInteract()
    {
        return !isPickedUp;
    }

    public void OnRelease()
    {
		Freeze = false;
        SetCanInteract(true);
		Reparent(GetTree().Root);
		EmitSignal(SignalName.PickedUpStateChanged, false);
		if(hoverChecker != null)
		{
			hoverChecker.SetIsHolding(false);
			hoverChecker = null;
		}
    }

    public void SetCanInteract(bool new_value)
    {
        isPickedUp = !new_value;
		EmitSignal(SignalName.PickedUpStateChanged, !isPickedUp);
    }
	public void ReceiveShapeCast(ShapeCast3D incoming_shape_cast)
	{
		presentShapeCast = incoming_shape_cast;
	}
	public void OnCollideWithSomething(Node thing)
	{
		EmitSignal(SignalName.CollidedWithSomething, 0.0f);
	}
}
