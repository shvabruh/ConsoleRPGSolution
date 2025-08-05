using ConsoleGameXD.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleGameXD.Models
{
    public class Item : IItem
    {
        public string Name { get; }

        public string Type { get; }

        public Item(string name, string type)
        { 
            Name = name;
            Type = type;
        }
        public void Use(ICharacter character)
        {
            if (character == null) throw new ArgumentNullException("Персонажа не существует");

            // стоит добавлять в инвентарь или изменять статы?
        }
    }
}
