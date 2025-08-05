using ConsoleGameXD.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleGameXD.Structs
{
    public struct Stats
    {
        // Базовые характеристики
        public int Health { get; set; }
        public int Mana { get; set; }
        public double MovementSpeed { get; set; }

        // Вторичные характеристики
        public int Strength { get; set; }
        public int Dexterity { get; set; }
        public int Intelligence { get; set; }
        public int Constitution { get; set; }

        // Эффекты от зелий и разных видов урона
        public StatusEffect ActiveEffects { get; set; }

        // Переопределенный ToString() для вывода характеристик и эффектов персонажа
        public override string ToString()
        {
            return $"STR: {Strength}, DEX: {Dexterity}, INT: {Intelligence}, CON: {Constitution}, " + Environment.NewLine +
                   $"HP: {Health}, MP: {Mana}, Speed: {MovementSpeed}" + Environment.NewLine + 
                   "Effects: {ActiveEffects}";
        }
    }
}
