using Godot;
using System;

public partial class TextSingleton : Node
{
    public static TextSingleton Instance { get; private set; }

	[Export]
	public TextBillboard textBillboard;

    public override void _Ready()
    {
        Instance = this;
    }


}
