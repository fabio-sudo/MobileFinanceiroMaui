using MauiFinanceApp.Views;


public class MainPage : TabbedPage
{
    public MainPage(IServiceProvider serviceProvider)
    {

        var financeiroPage = serviceProvider.GetService<FinanceiroPage>();
        var analisePage = serviceProvider.GetService<AnalisePage>();

        this.BarBackgroundColor = Color.FromHex("2c2c2c"); // Cor de fundo da barra de abas
        this.BarTextColor = Colors.White;
        this.SelectedTabColor = Colors.Tomato;



        if (financeiroPage != null)
        {
            financeiroPage.Title = "Financeiro";
            financeiroPage.IconImageSource = "money.png"; // ícone da aba
            this.Children.Add(financeiroPage);
        }

        if (analisePage != null)
        {
            analisePage.Title = "Análise";
            analisePage.IconImageSource = "chart.png"; // ícone da aba
            this.Children.Add(analisePage);
        }

    }
}
