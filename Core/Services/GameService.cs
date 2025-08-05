using ConsoleGameXD.Interfaces;
using ConsoleGameXD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleGameXD.Services
{
    /// <summary>
    /// Класс основной игровой логики (Оркестратор)
    /// </summary>
    public class GameService
    {
        private readonly IBattleService _battleService;

        public Player? Player { get; private set; }

        public List<Monster> Monsters { get; } = new();

        /// <summary>
        /// Метод создания персонажа
        /// </summary>
        public void CreatePlayer()
        { 
        
        }

        /// <summary>
        /// Метод рекурсивного спавна N монстров
        /// </summary>
        public void SpawnMonsters()
        { 
        
        }

        /// <summary>
        /// Сохраняет игру в файл .json
        /// </summary>
        /// <param name="path"></param>
        public void Save(string path)
        { 
        
        }

        /// <summary>
        /// Загружает игру из файла .json
        /// </summary>
        /// <param name="path"></param>
        public void Load(string path)
        { 
        
        }


    }
}
