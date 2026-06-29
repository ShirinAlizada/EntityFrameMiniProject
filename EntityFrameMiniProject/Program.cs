using EntityFrameMiniProject.Ui;

namespace EntityFrameMiniProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MenuService menu = new MenuService();
            menu.Run();
        }
    }
}
