using System.IO;
using System.Net.Http;
using System.Windows;
using System.Windows.Media.Imaging;
using Newtonsoft.Json;

namespace WeatherApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly string apiKey = File.ReadAllText("apikey.txt").Trim();
        private readonly string requestUrl = "https://api.openweathermap.org/data/2.5/weather";
        private string defaultCity = "Lübbecke";

        public MainWindow()
        {
            InitializeComponent();
            UpdateUI(defaultCity);
            textboxCity.Text = defaultCity;
        }


        public void UpdateUI(string city)
        {
            WeatherMapResponse result = GetWeatherData(city);

            string finalImage = "sun.png";
            string currentWeather = result.weather[0].main.ToLower();

            if (currentWeather.Contains("cloud"))
            {
                finalImage = "cloud.png";
            }
            else if (currentWeather.Contains("rain"))
            {
                finalImage = "rain.png";
            }
            else if (currentWeather.Contains("snow"))
            {
                finalImage = "snow.png";
            }

            backgroundImage.ImageSource = new BitmapImage(new Uri($"Images/{finalImage}", UriKind.Relative));

            labelTemp.Content = result.main.temp.ToString("F1") + "°C";
            labelFeelslike.Content = result.main.feels_like.ToString("F1") + "°C";

            labelContent.Content = result.weather[0].description;

            labelLon.Content = result.coord.lon.ToString("F2");
            labelLat.Content = result.coord.lat.ToString("F2");
        }

        public WeatherMapResponse GetWeatherData(string city)
        {
            HttpClient httpClient = new HttpClient();
            var finalUri = requestUrl + $"?q={city}&appid={apiKey}&units=metric";

            HttpResponseMessage httpResponse = httpClient.GetAsync(finalUri).Result;
            string response = httpResponse.Content.ReadAsStringAsync().Result;

            WeatherMapResponse weatherMapResponse =
                JsonConvert.DeserializeObject<WeatherMapResponse>(response);

            return weatherMapResponse;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            UpdateUI(textboxCity.Text.ToLower());
        }
    }
}