using _6_лаба;
using System;

class Program
{
	static void Main(string[] args)
	{

		CharacterFactory factory = new CharacterFactory();

		Character charA1 = factory.GetCharacter('A', "Arial", 12);
		Character charA2 = factory.GetCharacter('A', "Arial", 12); 
		Character charB = factory.GetCharacter('B', "Arial", 12);
		Character charA2Large = factory.GetCharacter('A', "Arial", 24);

		Console.WriteLine($"\nВсего создано уникальных символов: {factory.GetCount()}");

		Console.WriteLine("\nОтрисовка символов:");
		charA1.Draw(10, 20);
		charA2.Draw(15, 25); 
		charB.Draw(30, 40);
		charA2Large.Draw(5, 10);


		IImage imageProxy1 = new ImageProxy("photo1.jpg");
		IImage imageProxy2 = new ImageProxy("photo2.jpg");

		Console.WriteLine("\n--- Первая отрисовка изображения 1 (будет загрузка) ---");
		imageProxy1.Draw();
		Console.WriteLine($"Размер: {imageProxy1.GetWidth()}x{imageProxy1.GetHeight()}");

		Console.WriteLine("\n--- Вторая отрисовка изображения 1 (без загрузки) ---");
		imageProxy1.Draw();

		Console.WriteLine("\n--- Отрисовка изображения 2 (будет загрузка) ---");
		imageProxy2.Draw();


		IRenderingEngine screenEngine = new ScreenRenderer();
		IRenderingEngine printEngine = new PrintRenderer();

		Document doc = new Document(screenEngine);
		Page page1 = doc.CreatePage();

		GraphicObject rect = new Rectangle(screenEngine, 10, 20, 100, 50);
		GraphicObject ellipse = new Ellipse(screenEngine, 50, 60, 30, 20);
		GraphicObject line = new Line(screenEngine, 0, 0, 200, 100);

		page1.Add(rect);
		page1.Add(ellipse);
		page1.Add(line);

		Console.WriteLine("Документ с ScreenRenderer:");
		doc.RenderAll();

		Console.WriteLine("\nДокумент с PrintRenderer:");
		Document printDoc = new Document(printEngine);
		Page page2 = printDoc.CreatePage();

		GraphicObject rectPrint = new Rectangle(printEngine, 10, 20, 100, 50);
		GraphicObject ellipsePrint = new Ellipse(printEngine, 50, 60, 30, 20);

		page2.Add(rectPrint);
		page2.Add(ellipsePrint);

		printDoc.RenderAll();


		Page decoratedPage = new Page();

		GraphicObject simpleRect = new Rectangle(screenEngine, 100, 100, 50, 50);
		decoratedPage.Add(simpleRect);

		IDrawable borderedRect = new BorderDecorator(
			new Rectangle(screenEngine, 200, 100, 50, 50), 3);
		decoratedPage.Add(borderedRect);

		IDrawable shadowedEllipse = new ShadowDecorator(
			new Ellipse(screenEngine, 300, 100, 40, 30), 5);
		decoratedPage.Add(shadowedEllipse);

		IDrawable transparentLine = new TransparencyDecorator(
			new Line(screenEngine, 400, 100, 450, 150), 50);
		decoratedPage.Add(transparentLine);

		IDrawable decoratedShape = new BorderDecorator(
			new ShadowDecorator(
				new TransparencyDecorator(
					new Rectangle(screenEngine, 500, 100, 60, 40), 30), 4), 2);
		decoratedPage.Add(decoratedShape);

		Console.WriteLine("Декорированные объекты:");
		decoratedPage.Render();

		Document finalDoc = new Document(screenEngine);
		Page finalPage = finalDoc.CreatePage();

		finalPage.Add(new ImageProxy("background.jpg"));
		finalPage.Add(new ImageProxy("logo.png"));

		finalPage.Add(new BorderDecorator(new Rectangle(screenEngine, 50, 200, 150, 100), 2));
		finalPage.Add(new ShadowDecorator(new Ellipse(screenEngine, 300, 200, 50, 40), 3));
		finalPage.Add(new TransparencyDecorator(new Line(screenEngine, 400, 250, 600, 250), 40));

		Console.WriteLine("Финальный документ со всеми паттернами:");
		finalDoc.RenderAll();

		Console.ReadLine();
	}
}