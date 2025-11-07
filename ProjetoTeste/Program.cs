using ProjetoTeste;

public static class Main
{
	public static void Run()
	{
		Soma s = new Soma();
		Console.WriteLine($"{s.N1} + {s.N2} = {s.Somar()}");
	}
}