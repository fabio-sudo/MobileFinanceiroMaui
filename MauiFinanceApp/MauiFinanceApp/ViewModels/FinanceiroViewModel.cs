using MauiFinanceApp.Model;
using MauiFinanceApp.Services;
using PropertyChanged;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace MauiFinanceApp.ViewModels
{
    [AddINotifyPropertyChangedInterface]
    public class FinanceiroViewModel:INotifyPropertyChanged
    {
        //Filtro
        // Lista completa (sem filtros)
        public List<Transacao> _todasTransacoes = new();
        // Inicialize as propriedades não anuláveis para evitar CS8618
        public string FiltroDescricao { get; set; } = string.Empty;
        public DateTime? FiltroDataInicio { get; set; }
        public DateTime? FiltroDataFim { get; set; }



        //Atualizar interface utilizando Cast do metodo sobreescrevendo o mesmo
        public event PropertyChangedEventHandler? PropertyChanged;

        private void RaisePropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        //sqllite
        private readonly DatabaseService _database;

        [AlsoNotifyFor(nameof(TotalEntradas), nameof(TotalSaidas), nameof(Saldo))]
        public ObservableCollection<Transacao> Transacoes { get; set; } = new();

        public string Descricao { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public bool IsEntrada { get; set; } = true;

        public ICommand AdicionarEntradaCommand { get; }
        public ICommand AdicionarSaidaCommand { get; }
        public ICommand ExcluirCommand { get; }
        public ICommand LimparCommand { get; }

        //Totais
        public decimal TotalEntradas => Transacoes.Where(t => t.IsEntrada).Sum(t => t.Valor);
        public decimal TotalSaidas => Transacoes.Where(t => !t.IsEntrada).Sum(t => t.Valor);

        public decimal Saldo => TotalEntradas - TotalSaidas;

        public FinanceiroViewModel(DatabaseService database)
        {
            _database = database;

            //Notificar interface atualizações dos totais
            Transacoes.CollectionChanged += (s, e) =>
            {
                RaisePropertyChanged(nameof(TotalEntradas));
                RaisePropertyChanged(nameof(TotalSaidas));
                RaisePropertyChanged(nameof(Saldo));
            };


            //Comands vinculando com o metodos 
            AdicionarEntradaCommand = new Command(async () => { IsEntrada = true; await AdicionarTransacao(); });
            AdicionarSaidaCommand = new Command(async () => { IsEntrada = false; await AdicionarTransacao(); });
            ExcluirCommand = new Command<Transacao>(async (t) => await ExcluirTransacao(t));

            // Novo comando Limpar
            LimparCommand = new Command(async () => await LimparTransacoes());

            _ = CarregarTransacoes();
        }

        private async Task CarregarTransacoes()
        {
            Transacoes.Clear();
            var transacoes = await _database.GetTransacoesAsync();

            foreach (var t in transacoes)
            {
                Transacoes.Add(t);
            }

            //Adiciona todas as transações
            _todasTransacoes.AddRange(transacoes);


        }

        private async Task AdicionarTransacao()
        {
            if (string.IsNullOrWhiteSpace(Descricao) || Valor <= 0)
                return;

            var transacao = new Transacao
            {
                Descricao = Descricao,
                Valor = Valor,
                IsEntrada = IsEntrada,
                Data = DateTime.Now
            };

            await _database.SaveTransacaoAsync(transacao);
            await CarregarTransacoes();

            Descricao = string.Empty;
            Valor = 0;
            IsEntrada = true;
        }

        private async Task ExcluirTransacao(Transacao transacao)
        {
            await _database.DeleteTransacaoAsync(transacao);
            Transacoes.Remove(transacao);
        }

        public async Task LimparTransacoes()
        {
            await _database.DeleteAllTransacoesAsync();
            Transacoes.Clear();
        }

        public void AplicarFiltro(int filtroIndice, DateTime dataFiltro)
        {
            var filtrado = _todasTransacoes.AsEnumerable();

            // Exemplo: filtroIndice = 0 => Hoje, 1 => Este Mês, 2 => Todos
            switch (filtroIndice)
            {
                case 0: // Hoje
                    filtrado = filtrado.Where(t => t.Data.Date == dataFiltro.Date);
                    break;
                case 1: // Este mês
                    filtrado = filtrado.Where(t => t.Data.Month == dataFiltro.Month && t.Data.Year == dataFiltro.Year);
                    break;
                case 2: // Todos
                        // sem filtro de data
                    break;
            }

            // Se houver filtro de descrição
            if (!string.IsNullOrWhiteSpace(FiltroDescricao))
                filtrado = filtrado.Where(t => t.Descricao.Contains(FiltroDescricao, StringComparison.OrdinalIgnoreCase));

            Transacoes.Clear();
            foreach (var t in filtrado)
                Transacoes.Add(t);
        }

    }
}
