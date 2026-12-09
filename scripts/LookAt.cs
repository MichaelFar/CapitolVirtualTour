using Godot;
using System;
using System.Diagnostics.CodeAnalysis;

public partial class LookAt : Node3D
{
	// Called when the node enters the scene tree for the first time.
	[Export]public XRCamera3D camera;
	public override void _Ready()
	{
		if(camera == null)
		{
			camera = GetTree().Root.GetCamera3D() as XRCamera3D;
		}
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		Vector3 rotate_vector = Vector3.Zero;//new Vector3(XRServer.GetHmdTransform().Origin.X,XRServer.GetHmdTransform().Origin.Y, XRServer.GetHmdTransform().Origin.Z);
		LookAt(rotate_vector);
	}
}
