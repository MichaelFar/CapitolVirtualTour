using Godot;
using System;
using System.Collections.Generic;

public partial class HoverVolume : Area3D, IHover, IInteractable
{
	// Called when the node enters the scene tree for the first time.

	[Export] MeshInstance3D highlightMeshNode;
	private ShaderMaterial highlightShader;
	private List<ShaderMaterial> highlightShaders = new List<ShaderMaterial>();
	[Signal]
	public delegate void ShapeCastHoveringEventHandler(Node interaction_source);
	[Signal]
	public delegate void ShapeCastTriggeredEventHandler(Node3D reparent_object, Node interaction_source);
	[Signal]
	public delegate void ShapeCastReleasedEventHandler();
	[Signal]
	public delegate void OffHoveredEventHandler();
	[Export]
	public float outlineStrength = 1.08f;
	public bool isHoldingObject = false;
	private bool canHover = true;
	public override void _Ready()
	{
		if(highlightMeshNode != null)
		{
			highlightShader = highlightMeshNode.Mesh.SurfaceGetMaterial(0).NextPass as ShaderMaterial;
			for(int i = 0; i < highlightMeshNode.Mesh.GetSurfaceCount(); i++)
			{
				ShaderMaterial potential_shader = highlightMeshNode.Mesh.SurfaceGetMaterial(i).NextPass as ShaderMaterial;
				if(potential_shader != null)
				{
					highlightShaders.Add(potential_shader);
				}
				
			}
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
			highlightShader.SetShaderParameter("size", outlineStrength);
		}
		
			/*
			GD.Print(highlightShader.GetShaderParameter("size") + " is the value of size parameter");
			GD.Print("Shader is not null!");
			GD.Print(highlightShader);
			GD.Print(highlightShader.ResourceName);
			*/
		foreach(ShaderMaterial i in highlightShaders)
		{
			
			i.SetShaderParameter("size", outlineStrength);
		}
			EmitSignal(SignalName.ShapeCastHovering, shape_hovering);
		
    }

    public void OffHover()
    {
		if(highlightShader != null)
		{
			highlightShader.SetShaderParameter("size", 1.00);
			foreach(ShaderMaterial i in highlightShaders)
			{
				i.SetShaderParameter("size", 1.00);
			}
			
		}
		foreach(ShaderMaterial i in highlightShaders)
		{
			i.SetShaderParameter("size", 1.00);
		}
		EmitSignal(SignalName.OffHovered);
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
