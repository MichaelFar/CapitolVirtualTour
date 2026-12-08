using Godot;
using System;

public partial class ObjectSpawner : Marker3D
{
	// Called when the node enters the scene tree for the first time.
	[Export] private PackedScene sceneToSpawn;
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public void SpawnObject()
	{
		Node3D scene_instance = sceneToSpawn.Instantiate() as Node3D;
		GetTree().Root.AddChild(scene_instance);
		scene_instance.GlobalPosition = GlobalPosition;
		GD.Print("Instantiating " + scene_instance.Name);
	}
}
