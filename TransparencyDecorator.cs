using _6_лаба;
using System;

public class TransparencyDecorator : DrawableDecorator
{
	private int _transparencyPercent;

	public TransparencyDecorator(IDrawable wrappee, int transparencyPercent) : base(wrappee)
	{
		_transparencyPercent = transparencyPercent;
	}

	public override void Draw()
	{
		base.Draw();
		Console.Write($" [Прозрачность {_transparencyPercent}%]");
	}
}