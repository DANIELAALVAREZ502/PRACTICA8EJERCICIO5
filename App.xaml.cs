using Microsoft.Extensions.DependencyInjection;

namespace ControlesEJ5PRACT8_6439050
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new EjemploControlesPresentacion());
        }
    }
}