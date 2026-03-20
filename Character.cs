using System;

public class Character
{
	private char _symbol;
	private string _font;
	private int _fontSize;

	public Character(char symbol, string font, int fontSize)
	{
		_symbol = symbol;
		_font = font;
		_fontSize = fontSize;
	}

	public void Draw(int positionX, int positionY)
	{
		Console.WriteLine($"Символ '{_symbol}' (шрифт: {_font}, размер: {_fontSize}) на позиции ({positionX}, {positionY})");
	}
}