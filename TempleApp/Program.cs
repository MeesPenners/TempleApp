using System.Diagnostics;

namespace TempleApp;

public static class Program
{
	public static void Main()
	{
		try
		{
			new TempleProgram().Start();
		}
		catch (Exception exception)
		{
			Console.Error.WriteLine("The game could not start.");
			Console.Error.WriteLine(exception.Message);
		}
		finally
		{
			PauseBeforeExit();
		}
	}

	private static void PauseBeforeExit()
	{
		if (Debugger.IsAttached || Console.IsInputRedirected || Console.IsOutputRedirected)
		{
			return;
		}

		Console.WriteLine();
		Console.Write("Press any key to close...");
		Console.ReadKey(intercept: true);
	}
}
