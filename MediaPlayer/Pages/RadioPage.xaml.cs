using MediaPlayer.Classes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Policy;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MediaPlayer.Pages
{
    public partial class RadioPage : Page
    {
        System.Windows.Media.MediaPlayer mediaPlayer;
        string currentRadio = "";
        bool isPlaying = false;

        private readonly HttpClient _httpClient = new HttpClient();

        public static ObservableCollection<RadioStation> radioStations;

        public RadioPage()
        {
            InitializeComponent();

            mediaPlayer = new System.Windows.Media.MediaPlayer();

            radioStations = new ObservableCollection<RadioStation>();
        }

        private void btnPlay_Click(object sender, RoutedEventArgs e)
        {
            if (!isPlaying)
                mediaPlayer.Play();
            else
                mediaPlayer.Pause();

            isPlaying = !isPlaying;
        }

        private async void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            //currentRadio = tbRadio.Text;
            //mediaPlayer.Close();

            //var audioFile = TagLib.File.Create(tbRadio.Text);

            //if (audioFile.Tag.Pictures.Length > 0)
            //{
            //    var picture = audioFile.Tag.Pictures[0];

            //    byte[] imageData = picture.Data.Data;

            //    MemoryStream mStream = new MemoryStream();
            //    mStream.Write(imageData, 0, Convert.ToInt32(imageData.Length));
            //    mStream.Position = 0; // Сброс позиции потока

            //    BitmapImage bm = new BitmapImage();
            //    bm.BeginInit();
            //    bm.StreamSource = mStream;
            //    bm.CacheOption = BitmapCacheOption.OnLoad; // Опция, чтобы загрузить изображение в память
            //    bm.EndInit();
            //    bm.Freeze(); // Делает объект потокобезопасным
            //    mStream.Dispose(); // Теперь безопасно уничтожить 

            //    imgRadio.Source = bm;
            //    tbRadioName.Text = audioFile.Tag.Title;
            //}


            //using (var client = new WebClient())
            //{
            //    try
            //    {
            //        client.DownloadFile("https://radiojazzfm.ru/favicons/favicon-32x32.png", "img.png");

            //        if (File.Exists("img.png"))
            //        {
            //            if (File.Exists("..\\..\\..\\Images\\img.png"))
            //            {
            //                File.Delete("..\\..\\..\\Images\\img.png");
            //            }

            //            File.Move("img.png", "..\\..\\..\\Images\\img.png");
            //        }
            //    }
            //    catch (WebException ex){}
            //}

            //var bi = new BitmapImage();
            //bi.BeginInit();
            //bi.UriSource = new Uri("..\\..\\..\\Images\\img.png", UriKind.Relative);
            //bi.EndInit();

            //using (var httpClient = new HttpClient())
            //{
            //    var response = await httpClient.GetAsync("https://radiojazzfm.ru/favicons/favicon-32x32.png");
            //    response.EnsureSuccessStatusCode();

            //    var imageData = await response.Content.ReadAsStreamAsync();

            //    // Создаем BitmapImage
            //    var bitmapImage = new BitmapImage();
            //    bitmapImage.BeginInit();
            //    bitmapImage.StreamSource = imageData;
            //    bitmapImage.EndInit();

            //    imgRadio.Source = bitmapImage;
            //}

            //tbRadioName.Text = "Radio Jazz 89.1 - JAZZ Vocals";

            //mediaPlayer.Open(new Uri(currentRadio));
            //mediaPlayer.Play();
            //isPlaying = true;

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
                            var response = await httpClient.GetAsync(favicon);
                            response.EnsureSuccessStatusCode();

                            var imageData = await response.Content.ReadAsStreamAsync();

                            // Создаем BitmapImage
                            var bitmapImage = new BitmapImage();
                            bitmapImage.BeginInit();
                            bitmapImage.StreamSource = imageData;
                            bitmapImage.EndInit();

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
        }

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
                throw new Exception("Ошибка HTTP запроса: " + ex.Message);
            }
        }

        private void lbRadioStations_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private async void btnSearchRadioStations_Click(object sender, RoutedEventArgs e)
        {
            if (tbSearchRadioStations.Text != "")
            {
                radioStations = new ObservableCollection<RadioStation>();
                MainWindow.playerControl.radioStations = new ObservableCollection<RadioStation>();
                lbRadioStations.ItemsSource = null;

                string url = "https://de1.api.radio-browser.info/json/stations/search?limit=10&name=" + ReplaceSpacesForUrl(tbSearchRadioStations.Text) + "&hidebroken=true&order=clickcount&reverse=true"; // Ваш URL

                try
                {
                    string json = await GetJsonFromUrlAsync(url);

                    // Парсинг JSON
                    using (JsonDocument document = JsonDocument.Parse(json))
                    {
                        JsonElement root = document.RootElement;

                        if (root.ValueKind == JsonValueKind.Array && root.GetArrayLength() > 0) // Проверка на пустой массив
                        {
                            for (int i = 0; i < root.GetArrayLength(); i++)
                            {
                                JsonElement station = root[i];

                                using (var httpClient = new HttpClient())
                                {
                                    var response = await httpClient.GetAsync(station.GetProperty("favicon").GetString());
                                    response.EnsureSuccessStatusCode();

                                    var imageData = await response.Content.ReadAsStreamAsync();

                                    // Создаем BitmapImage
                                    var bitmapImage = new BitmapImage();
                                    bitmapImage.BeginInit();
                                    bitmapImage.StreamSource = imageData;
                                    bitmapImage.EndInit();

                                    MainWindow.playerControl.radioStations.Add(new RadioStation(station.GetProperty("name").GetString(), station.GetProperty("url_resolved").GetString(), station.GetProperty("tags").GetString(), station.GetProperty("favicon").GetString(), bitmapImage));

                                    if (MainWindow.playerControl.CurrentPlayingRadio != null)
                                        if (MainWindow.playerControl.radioStations[i].RadioStationUrl == MainWindow.playerControl.CurrentPlayingRadio.RadioStationUrl)
                                            MainWindow.playerControl.radioStations[i].IsPlaying = true;
                                }
                            }

                            //MainWindow.playerControl.radioStations = radioStations;
                        }
                        else
                        {
                            MessageBox.Show("Радиостанция не найдена или JSON ответ пуст.");
                        }
                    }

                }
                catch (Exception ex)
                {
                    //MessageBox.Show("Ошибка: " + ex.Message);
                }

                lbRadioStations.ItemsSource = MainWindow.playerControl.radioStations;
                lbMyRadioStations.ItemsSource = MainWindow.playerControl.radioStations;
            }
        }

        private string ReplaceSpacesForUrl(string name)
        {
            string completedName = name;

            for (int i = 0; i < completedName.Length; i++) {
                if (completedName[i] == ' ')
                    completedName.Replace(" ", "%20");
            }

            return completedName;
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

        private void lbMyRadioStations_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}