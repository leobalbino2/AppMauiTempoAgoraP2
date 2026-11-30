using MauiAppTempoAgora.Models;
using MauiAppTempoAgora.Services;
using System.Diagnostics;
using System.Globalization;

namespace MauiAppTempoAgora
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked_Previsao(object? sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(txt_cidade.Text))
                {
                    Tempo? t = await DataService.GetTempo(txt_cidade.Text);

                    if (t != null)
                    {
                        string dados_previsao = "";

                        dados_previsao = $"Cidade: {t.cidade} \n" +
                                         $"Latitude: {t.lat} \n" +
                                         $"Longitude: {t.lon} \n" +
                                         $"Descrição: {t.description} \n" +
                                         $"Temperatura: {t.temp} °C \n" +
                                         $"Temperatura Máxima: {t.temp_max} °C \n" +
                                         $"Temperatura Mínima: {t.temp_min} °C \n" +
                                         $"Sensação Térmica: {t.feels_like} °C \n" +
                                         $"Visibilidade: {t.visibility} m \n" +
                                         $"Nascer do Sol: {t.sunrise:HH:mm} \n" +
                                         $"Pôr do Sol: {t.sunset:HH:mm} \n";

                        lbl_previsao.Text = dados_previsao;

                        // muda o visual da tela de acordo com o icone que veio
                        MostrarPrevisaoCustomizada(t);

                        // InvariantCulture ja gera o numero com ponto, sem precisar do Replace
                        string lat = t.lat?.ToString(CultureInfo.InvariantCulture) ?? "0";
                        string lon = t.lon?.ToString(CultureInfo.InvariantCulture) ?? "0";

                        string mapa = $"https://embed.windy.com/embed.html?" +
                                      $"type=map&location=coordinates&metricRain=mm&" +
                                      $"metricTemp=ºC&metricWind=km/h&zoom=5&overlay=wind&" +
                                      $"product=ecmwf&level=surface&" +
                                      $"lat={lat}&lon={lon}";

                        wv_mapa.Source = mapa;

                        // requisito 1: grava no historico, mas so se nada veio nulo
                        if (t.TemTodosOsDados())
                        {
                            await App.Db.Insert(t);
                            lbl_status.Text = "Consulta salva no histórico.";
                        }
                        else
                        {
                            lbl_status.Text = "Alguns dados vieram vazios da API, então essa consulta não foi salva.";
                        }
                    }
                    else
                    {
                        lbl_status.Text = "Sem dados de previsão para essa cidade.";
                    }
                }
                else
                    throw new Exception("Informe a cidade");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Ops", ex.Message, "OK");
            }
        }

        // requisito 2: deixa a tela diferente conforme o tempo
        // a frase, as cores e o icone vem prontos da classe Tempo
        // assim a lista da tela inicial usa exatamente o mesmo estilo
        private void MostrarPrevisaoCustomizada(Tempo t)
        {
            lbl_resumo.Text = t.Resumo;

            lbl_resumo.TextColor = t.CorTexto;
            lbl_previsao.TextColor = t.CorTexto;
            brd_previsao.BackgroundColor = t.CorFundo;

            // mostra o icone que veio da API em tamanho grande
            img_icone.Source = t.IconeUrlGrande;

            brd_previsao.IsVisible = true;
        }

        private async void Button_Clicked_Localizacao(object? sender, EventArgs e)
        {
            try
            {
                GeolocationRequest request = new GeolocationRequest(
                    GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));

                Location? local = await Geolocation.Default.GetLocationAsync(request);

                Debug.WriteLine(local);

                if (local != null)
                {
                    string local_disp = $"Latitude: {local.Latitude} | " +
                        $"Longitude: {local.Longitude}";

                    lbl_status.Text = local_disp;

                    await GetCidade(local.Latitude, local.Longitude);
                }
                else
                {
                    lbl_status.Text = "Não foi possível obter a geolocalização...";
                }
            }
            catch (FeatureNotSupportedException fnsEx)
            {
                await DisplayAlertAsync("Erro: Dispositivo não Suporta", fnsEx.Message, "OK");
            }
            catch (FeatureNotEnabledException fneEx)
            {
                await DisplayAlertAsync("Erro: Localização Desabilitada", fneEx.Message, "OK");
            }
            catch (PermissionException pEx)
            {
                await DisplayAlertAsync("Erro: Permissão de Localização", pEx.Message, "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Erro", ex.Message, "OK");
            }
        }// Fecha método

        private async Task GetCidade(double lat, double lon)
        {
            try
            {
                IEnumerable<Placemark>? places = await Geocoding.Default.GetPlacemarksAsync(lat, lon);

                Placemark? place = places?.FirstOrDefault();

                Debug.WriteLine(place);

                if (place != null)
                {
                    if (!string.IsNullOrWhiteSpace(place.Locality))
                    {
                        txt_cidade.Text = place.Locality;
                    }
                    else if (!string.IsNullOrWhiteSpace(place.SubAdminArea))
                    {
                        txt_cidade.Text = place.SubAdminArea;
                    }
                    else if (!string.IsNullOrWhiteSpace(place.FeatureName))
                    {
                        txt_cidade.Text = place.FeatureName;
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Erro: Obtenção do nome da cidade:", ex.Message, "OK");
            }
        }
    }
}