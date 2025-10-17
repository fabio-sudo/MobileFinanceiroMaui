using MauiFinanceApp.ViewModels;

namespace MauiFinanceApp.Views
{

    public partial class FinanceiroPage : ContentPage
    {

        public FinanceiroPage(FinanceiroViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }


        //protected override void OnAppearing()
        //{
        //    base.OnAppearing();

        //    lottie.IsVisible = true;
        //    Dispatcher.StartTimer(TimeSpan.FromMilliseconds(8000), () =>
        //    {
        //        lottie.IsVisible = false;
        //        return false;
        //    });
        //}

        private async void btnLimpar_Clicked(object sender, EventArgs e)
        {
            bool resposta = await DisplayAlert("Confirmação",
                                       "Deseja realmente limpar todos os registros?",
                                       "Sim", "Não");

            if (resposta && BindingContext is FinanceiroViewModel vm)
            {
                await vm.LimparTransacoes();
            }
        }

        private void FiltroChanged(object sender, EventArgs e)
        {
            if (BindingContext is FinanceiroViewModel vm)
            {
                vm.AplicarFiltro(filtroPicker.SelectedIndex, dataFiltro.Date);
            }
        }

        private void LimparFiltro_Clicked(object sender, EventArgs e)
        {
            filtroPicker.SelectedIndex = 1; // Mês padrão
            dataFiltro.Date = DateTime.Today;

            if (BindingContext is FinanceiroViewModel vm)
            {
                vm.AplicarFiltro(filtroPicker.SelectedIndex, dataFiltro.Date);
            }
        }
    }
}