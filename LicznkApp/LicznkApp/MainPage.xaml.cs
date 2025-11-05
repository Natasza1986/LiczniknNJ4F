namespace LicznkApp;

public partial class MainPage : ContentPage
{
    int licznikNumer = 1;

    public MainPage()
    {
        InitializeComponent();
        DodajLicznik("Licznik 1");
    }

    void OnAddClicked(object sender, EventArgs e)
    {
        licznikNumer++;
        DodajLicznik("Licznik " + licznikNumer);
    }

    void DodajLicznik(string nazwa)
    {
        int wartosc = 0;

        var nazwaLabel = new Label { Text = nazwa, FontAttributes = FontAttributes.Bold };
        var wartoscLabel = new Label { Text = wartosc.ToString(), FontSize = 20, HorizontalOptions = LayoutOptions.Center };

        var plus = new Button { Text = "+", BackgroundColor = Microsoft.Maui.Graphics.Color.FromArgb("#87CEFA") ,  };
        var minus = new Button { Text = "-", BackgroundColor = Microsoft.Maui.Graphics.Color.FromArgb("#87CEFA") };

        plus.Clicked += (s, e) => { wartosc++; wartoscLabel.Text = wartosc.ToString(); };
        minus.Clicked += (s, e) => { wartosc--; wartoscLabel.Text = wartosc.ToString(); };

        var stack = new HorizontalStackLayout
        {
            Children = { minus, wartoscLabel, plus }
        };

        var box = new VerticalStackLayout
        {
            Children = { nazwaLabel, stack },
            Margin = new Thickness(0, 10)
        };

        LicznkLayout.Children.Add(box);
    }
}
