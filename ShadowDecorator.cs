using _6_лаба;
using System;

public class ShadowDecorator : DrawableDecorator
{
	private int _shadowIntensity;

	public ShadowDecorator(IDrawable wrappee, int shadowIntensity) : base(wrappee)
	{
		_shadowIntensity = shadowIntensity;
	}

	public override void Draw()
	{
		base.Draw();
		Console.Write($" [Тень интенсивностью {_shadowIntensity}]");
	}
}