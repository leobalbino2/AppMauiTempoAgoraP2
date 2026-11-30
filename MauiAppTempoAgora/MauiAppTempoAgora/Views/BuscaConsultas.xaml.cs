using MauiAppTempoAgora.Models;
using System.Collections.ObjectModel;

namespace MauiAppTempoAgora.Views;

public partial class BuscaConsultas : ContentPage
{
    ObservableCollection<Tempo> lista_resultado = new();

    public BuscaConsultas()
    {
        InitializeComponent();
        lst_resultado.ItemsSource = lista_resultado;

        // periodo preenchido com a ultima semana
        dtpck_inicio.Date = DateTime.Today.AddDays(-7);
        tmpck_inicio.Time = new TimeSpan(0, 0, 0);

        dtpck_fim.Date = DateTime.Today;
        tmpck_fim.Time = new TimeSpan(23, 59, 0);
    }

    private async void Button_Clicked_Buscar(object? sender, EventArgs e)
    {
        try
        {
            // junção da data DatePicker com a hora do TimePicker
            // Date e o Time podem ser nulos, por isso o ??
            DateTime inicio = (dtpck_inicio.Date ?? DateTime.Today).Date
                              + (tmpck_inicio.Time ?? TimeSpan.Zero);

            // é somado 59 segundos no final pra pegar as consultas feitas dentro do ultimo minuto
            DateTime fim = (dtpck_fim.Date ?? DateTime.Today).Date
                           + (tmpck_fim.Time ?? TimeSpan.Zero)
                           + TimeSpan.FromSeconds(59);

            if (fim < inicio)
                throw new Exception("A data final não pode ser antes da data inicial");

            string cidade = txt_cidade.Text?.Trim() ?? "";

            lista_resultado.Clear();

            List<Tempo> tmp = await App.Db.Search(cidade, inicio, fim);
            tmp.ForEach(i => lista_resultado.Add(i));

            if (lista_resultado.Count == 0)
                await DisplayAlertAsync("Busca", "Nenhuma consulta encontrada com esses filtros", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ops", ex.Message, "OK");
        }
    }
}
