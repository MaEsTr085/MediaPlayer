using MediaPlayer.Classes;
using MediaPlayer.Containers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace MediaPlayer.Model
{
    internal class MediaLoader
    {
        /// <summary>
        /// Получает все файлы из директории, включая поддиректории, 
        /// и отбирает из них треки и их альбомы,
        /// сохраняя данные в бд
        /// </summary>
        /// <param name="directoryPath">Путь к директории</param>
        public static void LoadMedia(string directoryPath)
        {
            List<string> files = GetFiles(directoryPath);

            using (var context = new MediaPlayerContext())
            {
                context.Tracks.AddRange(LoadTrackList(files));

                context.Albums.AddRange(GetAlbums(files));

                context.SaveChanges();
            }
        }

        /// <summary>
        /// Получает список треков
        /// </summary>
        /// <param name="files">Общий список файлов, из которых необходимо отобрать треки</param>
        /// <returns>Список треков</returns>
        private static List<Track> LoadTrackList(List<string> files)
        {
            List<Track> tracks = new List<Track>();

            foreach (var file in files)
            {
                try
                {
                    var audioFile = TagLib.File.Create(file);

                    if (audioFile != null && FileFormats.formats.IndexOf(audioFile.MimeType.Replace("taglib/", "")) != -1)
                    {
                        tracks.Add(new Track(audioFile.Tag.Title, string.Join("/", audioFile.Tag.Performers), audioFile.Tag.Album, audioFile.Tag.Year.ToString(), audioFile.Tag.Genres.Length > 0 ? string.Join(", ", audioFile.Tag.Genres) : "Неизвестно", string.Format("{0}", audioFile.Properties.Duration.ToString(@"mm\:ss")),
                            audioFile.Tag.Track, audioFile.Name));
                    }
                }
                catch(TagLib.UnsupportedFormatException ex) { }
            }

            return tracks;
        }

        /// <summary>
        /// Получает список альбомов
        /// </summary>
        /// <param name="files">Общий список файлов, из которых необходимо получить альбомы</param>
        /// <returns>Список альбомов</returns>
        private static List<Album> GetAlbums(List<string> files)
        {
            List<Album> albums = new List<Album>();

            List<string> albumsName = new List<string>();

            foreach (var file in files)
            {
                try
                {
                    var audioFile = TagLib.File.Create(file);

                    if (audioFile != null && FileFormats.formats.IndexOf(audioFile.MimeType.Replace("taglib/", "")) != -1)
                    {
                        if (audioFile.Tag.Album != null)
                            if (!albumsName.Contains(audioFile.Tag.Album))
                            {
                                if (audioFile.Tag.Track == 1)
                                {
                                    if (audioFile.Tag.Pictures.Length > 0)
                                    {
                                        var picture = audioFile.Tag.Pictures[0];

                                        byte[] imageData = picture.Data.Data;

                                        //MemoryStream mStream = new MemoryStream();
                                        //mStream.Write(imageData, 0, Convert.ToInt32(imageData.Length));
                                        //mStream.Position = 0; // Сброс позиции потока

                                        //BitmapImage bm = new BitmapImage();
                                        //bm.BeginInit();
                                        //bm.StreamSource = mStream;
                                        //bm.CacheOption = BitmapCacheOption.OnLoad; // Опция, чтобы загрузить изображение в память
                                        //bm.EndInit();
                                        //bm.Freeze(); // Делает объект потокобезопасным
                                        //mStream.Dispose(); // Теперь безопасно уничтожить 

                                        albums.Add(new Album(audioFile.Tag.Album, string.Join("/", audioFile.Tag.Performers), imageData));
                                    }
                                }
                            };
                    }
                }
                catch(TagLib.UnsupportedFormatException ex) { }
            }

            return albums;
        }

        /// <summary>
        /// Получает все файлы в указанной директории, включая поддиректории
        /// </summary>
        /// <param name="directoryPath">Путь к директории</param>
        /// <returns>Все файлы в директории и поддиректориях</returns>
        private static List<string> GetFiles(string directoryPath)
        {
            List<string> files = new List<string>();

            if (Directory.Exists(directoryPath))
            {
                List<string> dirs = new List<string>();
                if (Directory.GetDirectories(directoryPath) != null)
                    dirs = Directory.GetDirectories(directoryPath).ToList();

                if (dirs.Count > 0)
                    foreach (var dir in dirs)
                        files.AddRange(GetFilesInDirectory(dir));

                return files;
            }
            else
            {
                return files;
            }
        }

        /// <summary>
        /// Получает рекурсивно файлы в указанной директории
        /// </summary>
        /// <param name="directoryPath">Путь к директории</param>
        /// <returns>Все файлы в директории и поддиректориях</returns>
        private static List<string> GetFilesInDirectory(string directoryPath)
        {
            List<string> files = new List<string>();
            if (Directory.Exists(directoryPath))
            {
                List<string> dirs = new List<string>();
                if (Directory.GetDirectories(directoryPath) != null)
                    dirs = Directory.GetDirectories(directoryPath).ToList();

                if (Directory.GetFiles(directoryPath) != null)
                    files = Directory.GetFiles(directoryPath).ToList();

                foreach (var dir in dirs)
                {
                    files.AddRange(GetFilesInDirectory(dir));
                }

                return files;
            }
            else
            {
                return files;
            }
        }
    }
}
