using Godot;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public partial class HoverChecker : ShapeCast3D
{
	// Called when the node enters the scene tree for the first time.
	[Export]private Marker3D pickupParent;
	[Export]public XRController3D hand;
	[Export]private MeshInstance3D handMesh; 
	[Export]private Node3D objectToFollow;
	[Signal]public delegate void PickedUpStateChangedEventHandler(bool is_held);
	private bool isHolding = false;
	
	public override void _Ready()
	{
		
	}
	private List<IHover> hoverObjectList = new List<IHover>();

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		CheckForHoverObjects();
		//Rotation = hand.Rotation;
		//GlobalPosition = hand.GlobalPosition;
		TargetPosition = objectToFollow.Position;
	}

	public void CheckForHoverObjects()
	{
		if(hoverObjectList.Count > 0)
		{
			foreach(IHover i in hoverObjectList)
			{
				i.OffHover();
			}
			hoverObjectList = new List<IHover>();
		}
		for(int i = 0; i < GetCollisionCount(); i++)
		{
			IInteractable interactable_object = GetCollider(i) as IInteractable;
			if(interactable_object != null)
			{
				//GD.Print("Interactable found");
				if(interactable_object.CanInteract())
				{
					if(hand.IsButtonPressed("trigger_click"))
					{
						interactable_object.OnInteract(pickupParent, this);
						//GD.Print("Interacted with object");
					}
					
				}
				else
				{
					if(!hand.IsButtonPressed("trigger_click"))
					{
						interactable_object.OnRelease();
						//GD.Print("Interactable is " + (interactable_object as Node).Name);
						SetIsHolding(false);
					}
				}
				
			}
			IHover hover_object = GetCollider(i) as IHover;
			if(hover_object != null)
			{
				hoverObjectList.Add(hover_object);
				//GD.Print("Hover collider not null!");
				
				if(hover_object.CanHover())
				{
					hover_object.OnHover(this);
				}
			}
			
		}
		if(!hand.IsButtonPressed("trigger_click"))
		{
			//interactable_object.OnRelease();
			SetIsHolding(false);
		}
		/*
		SceneTreeTimer timer = GetTree().CreateTimer(0.01);
		timer.Timeout += () => CheckForHoverObjects();
		*/
	}
	public void SetIsHolding(bool new_value)
	{
		isHolding = new_value;
		handMesh.Visible = !new_value;
		EmitSignal(SignalName.PickedUpStateChanged, !isHolding);
	}
	public bool GetIsHolding()
	{
		return isHolding;
	}
}
