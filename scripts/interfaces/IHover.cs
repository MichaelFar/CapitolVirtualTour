using Godot;
using System;

public interface IHover
{
    
    public void OnHover(ShapeCast3D shape_hovering);
    public void OffHover();
    public bool CanHover();

    public void SetCanHover(bool new_value);
}
