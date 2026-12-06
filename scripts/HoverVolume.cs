using Godot;
using System;

public partial class HoverVolume : Area3D, IHover, IInteractable
{
	// Called when the node enters the scene tree for the first time.

	[Export] MeshInstance3D highlightMeshNode;
	private ShaderMaterial highlightShader;
	[Signal]
	public delegate void ShapeCastHoveringEventHandler(Node interaction_source);
	[Signal]
	public delegate void ShapeCastTriggeredEventHandler(Node3D reparent_object, Node interaction_source);
	[Signal]
	public delegate void ShapeCastReleasedEventHandler();
	[Signal]
	public delegate void OffHoveredEventHandler();
	public bool isHoldingObject = false;
	private bool canHover = true;
	public override void _Ready()
	{
		if(highlightMeshNode != null)
		{
			highlightShader = highlightMeshNode.Mesh.SurfaceGetMaterial(0).NextPass as ShaderMaterial;
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		//GD.Print("Hello?");
	}

    public void OnHover(ShapeCast3D shape_hovering)
    {
        if(highlightShader != null)
		{
			highlightShader.SetShaderParameter("size", 1.08);
			/*
			GD.Print(highlightShader.GetShaderParameter("size") + " is the value of size parameter");
			GD.Print("Shader is not null!");
			GD.Print(highlightShader);
			GD.Print(highlightShader.ResourceName);
			*/
			EmitSignal(SignalName.ShapeCastHovering, shape_hovering);
		}
		else
		{
			GD.Print("Hover shader is null!");
		}
    }

    public void OffHover()
    {
		if(highlightShader != null)
		{
			highlightShader.SetShaderParameter("size", 1.00);
			EmitSignal(SignalName.OffHovered);
		}
	}

	public void SetCanHover(bool new_value)
	{
		canHover = new_value;
	}

    public bool CanHover()
    {
        return true;
    }

    public void OnInteract(Node3D reparent_object, Node interaction_source)
    {
        EmitSignal(SignalName.ShapeCastTriggered, reparent_object, interaction_source);
    }

    public bool CanInteract()
    {
		return true;
    }

    public void SetCanInteract(bool new_value)
    {
        return;
    }

    public void OnRelease()
    {
        return;
    }
}
