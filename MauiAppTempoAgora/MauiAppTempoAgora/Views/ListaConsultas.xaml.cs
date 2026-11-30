using MauiAppTempoAgora.Models;
using System.Collections.ObjectModel;

namespace MauiAppTempoAgora.Views;

public partial class ListaConsultas : ContentPage
{
    // ObservableCollection atualiza a ListView sozinha quando adiciona ou remove itens
    ObservableCollection<Tempo> lista_consultas = new();

    public ListaConsultas()
    {
        InitializeComponent();
        lst_consultas.ItemsSource = lista_consultas;
    }

    // roda toda vez que a tela aparece, entao quando volta da consulta a lista ja vem atualizada
    protected async override void OnAppearing()
    {
        base.OnAppearing();
        await CarregarConsultas();
    }

    // pega tudo do banco e joga na lista da tela
    private async Task CarregarConsultas()
    {
        try
        {
            lista_consultas.Clear();
            List<Tempo> tmp = await App.Db.GetAll();
            tmp.ForEach(i => lista_consultas.Add(i));
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    // abre a tela de consulta ao web service
    private async void ToolbarItem_Clicked_NovaConsulta(object? sender, EventArgs e)
    {
        try
        {
            await Navigation.PushAsync(new MainPage());
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ops", ex.Message, "OK");
        }
    }

    // abre a tela de busca por cidade e periodo
    private async void ToolbarItem_Clicked_Buscar(object? sender, EventArgs e)
    {
        try
        {
            await Navigation.PushAsync(new BuscaConsultas());
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ops", ex.Message, "OK");
        }
    }

    // quando puxa a lista pra baixo ela recarrega
    private async void lst_consultas_Refreshing(object? sender, EventArgs e)
    {
        try
        {
            await CarregarConsultas();
        }
        finally
        {
            lst_consultas.IsRefreshing = false;
        }
    }

    // menu de contexto "Remover" (requisito 5)
    private async void MenuItem_Clicked_Remover(object? sender, EventArgs e)
    {
        try
        {
            // o BindingContext do MenuItem e a consulta da linha que foi clicada
            if (sender is not MenuItem selecionado || selecionado.BindingContext is not Tempo t)
                return;

            bool confirmacao = await DisplayAlertAsync(
                "Tem certeza?",
                $"Remover a consulta de {t.cidade} feita em {t.data_consulta:dd/MM/yyyy HH:mm}?",
                "Sim", "Não");

            if (confirmacao)
            {
                // apaga do banco e depois tira da lista da tela
                await App.Db.Delete(t.Id);
                lista_consultas.Remove(t);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ops", ex.Message, "OK");
        }
    }
}
