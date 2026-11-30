using MauiAppTempoAgora.Helpers;

namespace MauiAppTempoAgora
{
    public partial class App : Application
    {
        // conexao com o banco de dados
        static SQLiteDatabaseHelper? _db;

        public static SQLiteDatabaseHelper Db
        {
            get
            {
                // so cria o banco na primeira vez que alguem usar
                if (_db == null)
                {
                    string path = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                        "banco_sqlite_tempo.db3");

                    _db = new SQLiteDatabaseHelper(path);
                }

                return _db;
            }
        }

        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // tela inicial e lista de histórico (requisito 4)
            // NavigationPage pra conseguir navegar entre as telas com PushAsync
            Window janela = new Window(new NavigationPage(new Views.ListaConsultas()));

            // tamanhos da janela
            janela.Width = 420;
            janela.Height = 800;

            return janela;
        }
    }
}
