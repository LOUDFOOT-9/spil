namespace Spil;

// ═══════════════════════════════════════════════════════════════
// STATIC CLASS
// ═══════════════════════════════════════════════════════════════
// En static class kan ikke instantieres (ingen "new Program()")
// Bruges til utility methods eller entry points

static class Program
{
    // ═══════════════════════════════════════════════════════════════
    // STATIC METHOD
    // ═══════════════════════════════════════════════════════════════
    // Static metoder tilhører klassen, ikke en instans
    // Main er entry point for programmet

    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // ═══════════════════════════════════════════════════════════════
        // CONSTRUCTOR CALLl & POLYMORFI
        // ═══════════════════════════════════════════════════════════════
        // "new MainForm()" kalder MainForm's constructor
        // MainForm er en Form, så den kan bruges hvor Form forventes
        // Dette er polymorfi - MainForm behandles som en Form

        Application.Run(new MainForm());
    }
}
