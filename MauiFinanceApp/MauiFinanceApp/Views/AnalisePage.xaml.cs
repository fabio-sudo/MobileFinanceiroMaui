using MauiFinanceApp.Services;
using Microcharts;
using SkiaSharp;
using System.Text.Json;
using MauiFinanceApp.Model;

namespace MauiFinanceApp.Views
{
    public partial class AnalisePage : ContentPage
    {
        private readonly DatabaseService _database;

        public AnalisePage(DatabaseService database)
        {
            InitializeComponent();
            _database = database;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            filtroPicker.SelectedIndex = 1; // Mês
            //filtroPicker.SelectedIndex = 0;   // Todos
            dataFiltro.Date = DateTime.Today;
            await CarregarDados();
        }

        private async Task CarregarDados()
        {
            var todasTransacoes = await _database.GetTransacoesAsync();

            // --- Gráfico de pizza (sempre total geral, sem filtro) ---
            var totalEntradas = todasTransacoes.Where(t => t.IsEntrada).Sum(t => t.Valor);
            var totalSaidas = todasTransacoes.Where(t => !t.IsEntrada).Sum(t => t.Valor);

            pizzaChartView.Chart = new PieChart
            {
                Entries = new[]
                {
            new ChartEntry((float)totalEntradas)
            {
                Label = "Entradas",
                ValueLabel = totalEntradas.ToString("C"),
                Color = SKColor.Parse("#4CAF50"),
                ValueLabelColor = SKColors.White
            },
            new ChartEntry((float)totalSaidas)
            {
                Label = "Saídas",
                ValueLabel = totalSaidas.ToString("C"),
                Color = SKColor.Parse("#F44336"),
                ValueLabelColor = SKColors.White
            }
        },
                LabelTextSize = 28,
                BackgroundColor = SKColors.Transparent
            };

            // --- Aplica filtro para histórico e gráfico de colunas ---
            var transacoesFiltradas = AplicarFiltroData(todasTransacoes, filtroPicker.SelectedIndex, dataFiltro.Date);

            // Agrupa por período
            var historico = transacoesFiltradas
                .GroupBy(t => filtroPicker.SelectedIndex == 0 ? t.Data.ToString("dd/MM/yyyy") :
                              filtroPicker.SelectedIndex == 1 ? t.Data.ToString("MM/yyyy") :
                              t.Data.Year.ToString())
                .Select(g => new
                {
                    Periodo = g.Key,
                    Entradas = g.Where(t => t.IsEntrada).Sum(t => t.Valor),
                    Saidas = g.Where(t => !t.IsEntrada).Sum(t => t.Valor)
                })
                .OrderBy(h => h.Periodo)
                .ToList();

            historicoView.ItemsSource = historico
                .Select(h => new
                {
                    Mes = h.Periodo,
                    Tipo = "Histórico",
                    Total = h.Entradas - h.Saidas
                })
                .ToList();

            // --- Gráfico de colunas horizontal ---
            linhaChartView.Chart = new BarChart
            {
                Entries = historico
                    .SelectMany(h => new[]
                    {
            new ChartEntry((float)h.Entradas)
            {
                Label = h.Periodo,
                ValueLabel = h.Entradas.ToString("C"),
                Color = SKColor.Parse("#4CAF50")
            },
            new ChartEntry((float)h.Saidas)
            {
                Label = h.Periodo,
                ValueLabel = h.Saidas.ToString("C"),
                Color = SKColor.Parse("#F44336")
            }
                    })
                    .ToArray(),
                LabelTextSize = 20,
                ValueLabelOrientation = Orientation.Horizontal,
                BackgroundColor = SKColors.Transparent,
                IsAnimated = true
            };
        }


        private List<Transacao> AplicarFiltroData(List<Transacao> transacoes, int filtroIndice, DateTime dataFiltro)
        {
            return filtroIndice switch
            {
                0 => transacoes.Where(t => t.Data.Date == dataFiltro.Date).ToList(),
                1 => transacoes.Where(t => t.Data.Month == dataFiltro.Month && t.Data.Year == dataFiltro.Year).ToList(),
                2 => transacoes.Where(t => t.Data.Year == dataFiltro.Year).ToList(),
                _ => transacoes
            };
        }

        private List<Transacao> AplicarFiltroTipo(List<Transacao> transacoes, int tipoIndice)
        {
            return tipoIndice switch
            {
                1 => transacoes.Where(t => t.IsEntrada).ToList(),  // Entradas
                2 => transacoes.Where(t => !t.IsEntrada).ToList(), // Saídas
                _ => transacoes
            };
        }

        private async void FiltroChanged(object sender, EventArgs e)
        {
            await CarregarDados();
        }

        private async void LimparFiltro_Clicked(object sender, EventArgs e)
        {
            filtroPicker.SelectedIndex = 1;
            //tipoPicker.SelectedIndex = 0;
            dataFiltro.Date = DateTime.Today;
            await CarregarDados();
        }

        private async void ExportarJson_Clicked(object sender, EventArgs e)
        {
            try
            {
                var transacoes = await _database.GetTransacoesAsync();
                var json = JsonSerializer.Serialize(transacoes, new JsonSerializerOptions
                {
                    WriteIndented = true
                });

                var filePath = Path.Combine(FileSystem.CacheDirectory, "transacoes.json");
                File.WriteAllText(filePath, json);

                await Share.RequestAsync(new ShareFileRequest
                {
                    Title = "Exportar transações",
                    File = new ShareFile(filePath)
                });
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro", $"Não foi possível exportar: {ex.Message}", "OK");
            }
        }
    }
}
