using SQLite;
using MauiFinanceApp.Model;

namespace MauiFinanceApp.Services
{
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _db;

        public DatabaseService(string dbPath)
        {
            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<Transacao>().Wait();
        }

        public Task<List<Transacao>> GetTransacoesAsync()
        {
            return _db.Table<Transacao>().OrderByDescending(t => t.Data).ToListAsync();
        }

        public Task<int> SaveTransacaoAsync(Transacao transacao)
        {
            transacao.Valor = transacao.Valor/100; // Garantir que o valor esteja correto

            if (transacao.Id != 0)
                return _db.UpdateAsync(transacao);
            else
                return _db.InsertAsync(transacao);
        }

        public Task<int> DeleteTransacaoAsync(Transacao transacao)
        {
            return _db.DeleteAsync(transacao);
        }

        public Task<int> DeleteAllTransacoesAsync()
        {
            return _db.DeleteAllAsync<Transacao>();
        }
    }
}
