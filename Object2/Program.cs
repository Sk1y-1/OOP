namespace Object2
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            using Mutex mutex = new (true, "Object2Mutex", out bool IsFirst);
            if (!IsFirst) return;

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}