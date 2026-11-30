using MauiAppTempoAgora.Models;
using SQLite;

namespace MauiAppTempoAgora.Helpers
{
    // classe que faz toda a comunicacao com o banco SQLite
    // mesmo esquema do app Minhas Compras
    public class SQLiteDatabaseHelper
    {
        readonly SQLiteAsyncConnection _conn;

        public SQLiteDatabaseHelper(string path)
        {
            _conn = new SQLiteAsyncConnection(path);

            // cria a tabela Tempo se ainda nao existir
            _conn.CreateTableAsync<Tempo>().Wait();
        }

        // grava uma consulta no historico
        public Task<int> Insert(Tempo t)
        {
            return _conn.InsertAsync(t);
        }

        // remove uma consulta pelo id
        public Task<int> Delete(int id)
        {
            return _conn.Table<Tempo>().DeleteAsync(i => i.Id == id);
        }

        // traz todas as consultas, da mais nova pra mais antiga
        public Task<List<Tempo>> GetAll()
        {
            return _conn.Table<Tempo>()
                        .OrderByDescending(i => i.data_consulta)
                        .ToListAsync();
        }

        // busca por cidade e pelo periodo (data e hora inicial e final)
        public Task<List<Tempo>> Search(string cidade, DateTime inicio, DateTime fim)
        {
            var consulta = _conn.Table<Tempo>()
                                .Where(i => i.data_consulta >= inicio && i.data_consulta <= fim);

            // se a cidade estiver vazia busca so pelo periodo
            // o Contains vira um LIKE '%cidade%' no SQLite
            if (!string.IsNullOrWhiteSpace(cidade))
                consulta = consulta.Where(i => i.cidade!.Contains(cidade));

            return consulta.OrderByDescending(i => i.data_consulta).ToListAsync();
        }
    }
}
