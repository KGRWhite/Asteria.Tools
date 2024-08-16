namespace Asteria.Tools;

public static class AsteriaDev
{
    private static bool _isEnabled = false;
    public static bool IsEnabled => _isEnabled;
    public static void Enable(bool enabled)
    {
        _isEnabled = enabled;
    }

    public static void Print(string message)
    {
        if (IsEnabled)
        {
            Console.WriteLine("AsteriaLog-" + DateTime.Now.ToString("yyyyMMddHHmmss") + ": " + message);
        }
    }
}
