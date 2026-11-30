using SQLite;

namespace MauiAppTempoAgora.Models
{
    // classe Tempo guarda os dados que vem da API da Open Weather
    // tambem vira a tabela do historico no SQLite
    public class Tempo
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        // o NotNull faz o banco rejeitar valores nulos nesses campos
        [NotNull]
        public string? cidade { get; set; }

        [NotNull]
        public DateTime data_consulta { get; set; }

        [NotNull]
        public double? lon { get; set; }

        [NotNull]
        public double? lat { get; set; }

        [NotNull]
        public double? temp_min { get; set; }

        [NotNull]
        public double? temp_max { get; set; }

        [NotNull]
        public double? temp { get; set; }

        [NotNull]
        public double? feels_like { get; set; }

        [NotNull]
        public int? timezone { get; set; }

        [NotNull]
        public int? visibility { get; set; }

        [NotNull]
        public string? description { get; set; }

        [NotNull]
        public string? icon { get; set; }

        [NotNull]
        public DateTime? sunrise { get; set; }

        [NotNull]
        public DateTime? sunset { get; set; }

        // campos com Ignore não vira coluna no banco
        // link do icone pequeno, usado na lista
        [Ignore]
        public string IconeUrl
        {
            get { return $"https://openweathermap.org/img/wn/{icon}@2x.png"; }
        }

        // link do icone grande, usado na tela de consulta
        [Ignore]
        public string IconeUrlGrande
        {
            get { return $"https://openweathermap.org/img/wn/{icon}@4x.png"; }
        }

        // o icone vem tipo "10d" ou "01n"
        // os 2 primeiros numeros dizem o tipo do tempo
        [Ignore]
        public string CodigoIcone
        {
            get
            {
                if (icon != null && icon.Length >= 2)
                    return icon.Substring(0, 2);

                return "";
            }
        }

        // a letra no final diz se e dia (d) ou noite (n)
        [Ignore]
        public bool EhNoite
        {
            get { return icon != null && icon.EndsWith("n"); }
        }

        // frase que aparece de acordo com o tempo (requisito 2)
        [Ignore]
        public string Resumo
        {
            get
            {
                switch (CodigoIcone)
                {
                    case "01":
                        return EhNoite ? "Céu limpo, noite tranquila" : "Céu limpo, dia de sol";

                    case "02":
                    case "03":
                    case "04":
                        return "Tempo nublado";

                    case "09":
                    case "10":
                        return "Está chovendo, leve o guarda-chuva";

                    case "11":
                        return "Tempestade, melhor não sair";

                    case "13":
                        return "Está nevando";

                    case "50":
                        return "Neblina, cuidado na estrada";

                    default:
                        return description ?? "";
                }
            }
        }

        // cor do fundo do cartao de acordo com o tempo
        [Ignore]
        public Color CorFundo
        {
            get
            {
                // de noite o fundo fica sempre escuro
                if (EhNoite)
                    return Color.FromArgb("#37474F");

                switch (CodigoIcone)
                {
                    case "01":
                        return Color.FromArgb("#FFD54F");

                    case "02":
                    case "03":
                    case "04":
                        return Color.FromArgb("#B0BEC5");

                    case "09":
                    case "10":
                        return Color.FromArgb("#64B5F6");

                    case "11":
                        return Color.FromArgb("#78909C");

                    case "13":
                        return Color.FromArgb("#E1F5FE");

                    case "50":
                        return Color.FromArgb("#CFD8DC");

                    default:
                        return Colors.LightGray;
                }
            }
        }

        // letra branca de noite e preta de dia, pra dar pra ler
        [Ignore]
        public Color CorTexto
        {
            get { return EhNoite ? Colors.White : Colors.Black; }
        }

        // confere se todos os dados vieram preenchidos da API
        // só é gravado no banco se isso der true (requisito de nao gravar nulo)
        public bool TemTodosOsDados()
        {
            return !string.IsNullOrWhiteSpace(cidade)
                && lon != null
                && lat != null
                && temp_min != null
                && temp_max != null
                && temp != null
                && feels_like != null
                && timezone != null
                && visibility != null
                && !string.IsNullOrWhiteSpace(description)
                && !string.IsNullOrWhiteSpace(icon)
                && sunrise != null
                && sunset != null;
        }
    }
}