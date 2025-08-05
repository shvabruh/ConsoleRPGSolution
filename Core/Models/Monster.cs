using ConsoleGameXD.Structs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleGameXD.Models
{
    public class Monster: Character
    {
        /// <summary>
        /// Получаем вид монстра
        /// </summary>
        public string Species { get; }

        // конструктор name = вид + статы
        public Monster(string name, Stats stats, string species) : base(name, stats)
        {
            Species = species;
        }
    }
}
