using Godot;

namespace Game.Obstacles.Saw;

public partial class Sprite : Sprite2D
{
	public override void _Process(double delta)
	{
		Rotate(9.42f * (float)delta);
	}
}
