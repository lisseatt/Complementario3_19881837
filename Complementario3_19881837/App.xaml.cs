using Microsoft.Extensions.DependencyInjection;

namespace Complementario3_19881837
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new Promedio());
        }
    }
}