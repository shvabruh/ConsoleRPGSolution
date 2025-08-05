using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Xml;

namespace ConsoleGameXD.Utils
{
    /// <summary>
    /// Класс для сохранения в json
    /// </summary>
    public class Storage
    {
        public string FolderPath { get; set; }

        /// <summary>
        /// Метод для сериализации сохранений в формате json
        /// </summary>
        /// <param name="player"></param>
        /// <param name="fileName"></param>
        public void Serialize(Models.Player player, string fileName)
        { 
            // Создаем папку по установленному пути до папки
            Directory.CreateDirectory(FolderPath);

            string filePath = Path.Combine(FolderPath, $"{fileName}.json");

            var dto = new
            {
                player.ID,
                player.Name,
                player.Level,
                player.Inventory,
                player.CharachterStats

            };

            File.WriteAllText(filePath, JsonConvert.SerializeObject(dto));
        }

        /// <summary>
        /// Метод для десериализации сохранений в формате json
        /// </summary>
        /// <param name="fileName"></param>
        /// <exception cref="FileNotFoundException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public void Deserialize(string fileName)
        {
            string filePath = Path.Combine(FolderPath, $"{fileName}.json");

            // Проверяем существует ли файл
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Файл сохранения {filePath} не найден");
            }

            string json = File.ReadAllText(filePath);

            // Десериализуем JSON в объект Player
            var player = JsonConvert.DeserializeObject<Models.Player>(json);

            // Проверка что десериализация прошла успешно
            if (player == null)
            {
                throw new InvalidOperationException("Не удалось десериализовать файл сохранения");
            }

        }
    }
}
