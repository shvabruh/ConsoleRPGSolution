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
    /// Расширяет базового персонажа - Игрок
    /// </summary>
    public class Player: Character
    {
        public CharacterClass Class { get; }

        public List<IItem> Inventory { get; } = new List<IItem> { };

        public event EventHandler<ItemEventArgs> OnItemEquiped;
        public event EventHandler<ItemEventArgs> OnItemRemoved;

        public Player(string name, CharacterClass characterClass, Stats stats) : base(name, stats)
        { 
            Class = characterClass;
            OnLevelUp += (s, e) => Console.WriteLine($"[Event]{Name} достиг уровня {e.NewLevel}");
        }
        /// <summary>
        /// Метод добавления предмета в инвентарь
        /// </summary>
        /// <param name="item"></param>
        public void AddItem(IItem item)
        { 
            Inventory.Add(item);
            OnItemEquiped?.Invoke(this, new ItemEventArgs(item));
        }

        /// <summary>
        /// Метод для удаления предммета из инвентаря
        /// </summary>
        /// <param name="item"></param>
        public void RemoveItem(IItem item)
        { 
            Inventory.Remove(item);
            OnItemRemoved?.Invoke(this, new ItemEventArgs(item));
        }

    }
}
