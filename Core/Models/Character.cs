using ConsoleGameXD.Enums;
using ConsoleGameXD.Events;
using ConsoleGameXD.Interfaces;
using ConsoleGameXD.Structs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleGameXD.Models
{
    /// <summary>
    /// Абстрактный класс реализации модели персонажа
    /// </summary>
    public abstract class Character : ICharacter
    {
        /// <summary>
        /// Статический счетчик для уникальных ID
        /// </summary>
        private static int _nextID = 1;

        public int ID { get; }
        public string Name { get; }
        public int Level { get; protected set; }

        public StatusEffect StatusEffect { get; set; }
        public Stats CharachterStats { get ; protected set; }

        // конструктор
        public Character(string name, Stats stats)
        {
            if (ID == 0) throw new NullReferenceException("ID персонажа не может быть '0'");
            if (Name == null) throw new NullReferenceException("Имя персонажа не может быть null");
            if (Level == 0) throw new NullReferenceException("Уровень персонажа не может быть '0'");
            
            ID = _nextID;
            Name = name;
            CharachterStats = stats;
        }

        // событие по достижении нового уровня
        public event EventHandler<LevelUpEventArgs> OnLevelUp;

        /// <summary>
        /// Метод набора опыта
        /// </summary>
        /// <param name="xp"></param>
        public virtual void GainExperience(int xp)
        {
            // проверка что xp не отрицательный через throw new
            // сделать в цикле пока достаточно xp до повышения уровня (while)
            if (xp == 0) throw new NullReferenceException("XP персонажа не может быть равно '0'");
            // написать проверку что хр может быть только +

            var levelUp = 100;
            while(xp >= levelUp * Level && Level <= 50)
            {
                xp -= levelUp * Level;
                Level++;
                OnLevelUp?.Invoke(this, new LevelUpEventArgs(this, Level));
            }
        }

        /// <summary>
        /// Метод для лечения / увеличения xp
        /// </summary>
        /// <param name="amount"></param>
        public void Heal(int amount)
        {
            CharachterStats = CharachterStats with
            {
                Health = CharachterStats.Health + amount
            };
        }

        /// <summary>
        /// Метод для получения урона
        /// </summary>
        /// <param name="amount"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void TakeDamage(int amount)
        {
            CharachterStats = CharachterStats with
            {
                Health = Math.Max(0, CharachterStats.Health - amount)
            };
        }

        public override string ToString()
        {
            return $"{Name}(L{Level})-{CharachterStats}";
        }

    }
}
