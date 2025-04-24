using MediaPlayer.Classes;
using MediaPlayer.Containers;
using MediaPlayer.Model;
using MediaPlayer.UserControls;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace MediaPlayer.Pages
{
    public partial class RadioPage : Page
    {
        private readonly HttpClient _httpClient = new HttpClient();

        MainWindow mainWindow = ((MainWindow)Application.Current.MainWindow);

        public RadioPage()
        {
            InitializeComponent();
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            //if (AudioLists.myRadioStations != null)
            //{
            //    foreach (var radio in AudioLists.myRadioStations)
            //    {
            //        BitmapImage bitmapImage = new BitmapImage();

            //        using (var httpClient = new HttpClient())
            //        {
            //            try
            //            {
            //                var response = await httpClient.GetAsync(radio.Favicon);
            //                response.EnsureSuccessStatusCode();

            //                var imageData = await response.Content.ReadAsStreamAsync();
            //                bitmapImage.BeginInit();
            //                bitmapImage.StreamSource = imageData;
            //                bitmapImage.EndInit();

            //                //byte[] buffer = new byte[imageData.Length];

            //                //imageData.Read(buffer, 0, buffer.Length);
            //            }
            //            catch { }

            //            //byte[] buffer = new byte[imageData.Length];

            //            //imageData.Read(buffer, 0, buffer.Length);
            //        }
            //    }
            //}

            lvMyRadioStations.ItemsSource = AudioLists.myRadioStations;
        }

        private async void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            string url = "https://de1.api.radio-browser.info/json/stations/search?limit=10&name=Jazz%2089.1&hidebroken=true&order=clickcount&reverse=true"; // Ваш URL

            try
            {
                string json = await GetJsonFromUrlAsync(url);

                // Парсинг JSON
                using (JsonDocument document = JsonDocument.Parse(json))
                {
                    JsonElement root = document.RootElement;

                    if (root.ValueKind == JsonValueKind.Array && root.GetArrayLength() > 0) // Проверка на пустой массив
                    {
                        JsonElement firstStation = root[0];

                        string name = firstStation.GetProperty("name").GetString();
                        string stationUrl = firstStation.GetProperty("url_resolved").GetString();
                        string favicon = firstStation.GetProperty("favicon").GetString();

                        // Используйте полученные данные
                        MessageBox.Show($"Название: {name}\nURL: {stationUrl}\nFavicon: {favicon}");

                        // Или обновите элементы UI
                        // ExampleTextBlock.Text = name; // Пример обновления текстового блока
                        // ...

                        using (var httpClient = new HttpClient())
                        {
                            var bitmapImage = new BitmapImage();

                            try
                            {
                                var response = await httpClient.GetAsync(favicon);
                                response.EnsureSuccessStatusCode();

                                var imageData = await response.Content.ReadAsStreamAsync();

                                bitmapImage.BeginInit();
                                bitmapImage.StreamSource = imageData;
                                bitmapImage.EndInit();
                            }
                            catch { }

                            //imgRadio.Source = bitmapImage;
                        }

                        //tbRadioName.Text = name;

                        //mediaPlayer.Open(new Uri(stationUrl));
                        //mediaPlayer.Play();
                        //isPlaying = true;
                    }
                    else
                    {
                        MessageBox.Show("Радиостанция не найдена или JSON ответ пуст.");
                    }

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        } // Потом удалить

        private async Task<string> GetJsonFromUrlAsync(string url)
        {
            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode(); // Проверка на успешный ответ

                return await response.Content.ReadAsStringAsync();

            }
            catch (HttpRequestException ex)
            {
                mainWindow.MessagePopup.Show("Ошибка запроса: " + ex.Message);

                throw new Exception();
            }
        }

        private void lbRadioStations_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private async void btnSearchRadioStations_Click(object sender, RoutedEventArgs e)
        {
            if (tbSearchRadioStations.Text != "")
            {
                string url = "https://de1.api.radio-browser.info/json/stations/search?limit=10&name=" + ReplaceSpacesForUrl(tbSearchRadioStations.Text) + "&hidebroken=true&order=clickcount&reverse=true"; // Ваш URL

                url = url.Replace(" ", "^%20");

                try
                {
                    AudioLists.radioStations.Clear();

                    string json = await GetJsonFromUrlAsync(url);

                    // Парсинг JSON
                    using (JsonDocument document = JsonDocument.Parse(json))
                    {
                        JsonElement root = document.RootElement;

                        if (root.ValueKind == JsonValueKind.Array && root.GetArrayLength() > 0) // Проверка на пустой массив
                        {
                            for (int i = 0; i < root.GetArrayLength(); i++)
                            {
                                RadioStation radioStation = new RadioStation();

                                JsonElement station = root[i];

                                using (var httpClient = new HttpClient())
                                {
                                    var bitmapImage = new BitmapImage();
                                    byte[] faviconData = new byte[0];

                                    if (station.GetProperty("favicon").GetString() == "")
                                    {
                                        BitmapImage blankRadioFavicon = new BitmapImage();
                                        blankRadioFavicon.BeginInit();
                                        blankRadioFavicon.UriSource = new Uri("pack://application:,,,/Images/blank_radio.png");
                                        blankRadioFavicon.EndInit();

                                        byte[] imageData = ImageConverter.BitmapImageToByteArray(blankRadioFavicon);

                                        AudioLists.radioStations.Add(new RadioStation(station.GetProperty("name").GetString(), station.GetProperty("url_resolved").GetString(), radioStation.Genre = station.GetProperty("tags").GetString(), "", imageData));
                                    }
                                    else
                                    {
                                        var response = await httpClient.GetAsync(station.GetProperty("favicon").GetString());
                                        response.EnsureSuccessStatusCode();

                                        var imageData = await response.Content.ReadAsStreamAsync();
                                        bitmapImage.BeginInit();
                                        bitmapImage.StreamSource = imageData;
                                        bitmapImage.EndInit();

                                        AudioLists.radioStations.Add(new RadioStation(station.GetProperty("name").GetString(), station.GetProperty("url_resolved").GetString(), radioStation.Genre = station.GetProperty("tags").GetString(), station.GetProperty("favicon").GetString(), bitmapImage));
                                    }
                                }
                            }
                        }
                        else
                        {
                            mainWindow.MessagePopup.Show("Радиостанция не найдена или JSON ответ пуст.");
                        }
                    }

                }
                catch (Exception ex)
                {
                    mainWindow.MessagePopup.Show("Ошибка: " + ex.Message + "\n" + ex.StackTrace);
                }

                lbRadioStations.ItemsSource = AudioLists.radioStations;
            }
        }

        private string ReplaceSpacesForUrl(string name)
        {
            return name.Replace(" ", "%20");
        }

        private void btnPlayRadio_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button?.DataContext;

            var radio = item as RadioStation;
            if (radio != null)
            {
                MainWindow.playerControl.PlayRadio(radio);
            }
        }

        private void btnAddRadioToCollection_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button?.DataContext;

            var radio = item as RadioStation;
            if (radio != null)
            {
                using (var context = new MediaPlayerContext())
                {
                    context.RadioStations.Add(new RadioStation { RadioStationName = radio.RadioStationName, RadioStationUrl = radio.RadioStationUrl, 
                        Favicon = radio.Favicon, Genre = radio.Genre, RadioStationFaviconData = radio.RadioStationFaviconData});

                    context.SaveChanges();

                    AudioLists.myRadioStations.Add(context.RadioStations.OrderBy(r => r.Id).Last());

                    mainWindow.MessagePopup.Show($"Радиостанция {radio.RadioStationName} добавлена в коллекцию");
                }
            }
        }

        private byte[] ConvertImageToByteArray(System.Drawing.Image image)
        {
            using (MemoryStream memoryStream = new MemoryStream())
            {
                image.Save(memoryStream, ImageFormat.Png);
                return memoryStream.ToArray();
            }
        } // Удалить


        private void btnRemoveRadioStation_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button?.DataContext;

            var radio = item as RadioStation;
            if (radio != null)
            {
                using (var context = new MediaPlayerContext())
                {

                    //foreach (var radioStation in context.RadioStations.ToList())
                    //{
                    //    if (radio.RadioStationUrl == radioStation.RadioStationUrl)
                    //    {
                    //        RadioStation radioStationDB = new() { Id = radioStation.Id };
                    //        context.RadioStations.Attach(radioStationDB);
                    //        context.RadioStations.Remove(radioStationDB);
                    //    }
                    //}

                    context.RadioStations.Remove(radio);

                    //RadioStationDB radioStationDB = new() { Id = 1 };
                    //context.MyRadioStations.Attach(radioStationDB);
                    //context.MyRadioStations.Remove(radioStationDB);

                    context.SaveChanges();

                    mainWindow.MessagePopup.Show($"Радиостанция {radio.RadioStationName} удалена из коллекции");
                }

                AudioLists.myRadioStations.Remove(radio);
            }
        }

        private void btnPlayMyRadioStation_Click(object sender, RoutedEventArgs e)
        {
            AudioLists.radioStations = AudioLists.myRadioStations;

            var button = sender as Button;
            var item = button?.DataContext;

            var radio = item as RadioStation;
            if (radio != null)
                MainWindow.playerControl.PlayRadio(radio);
        }
    }
}