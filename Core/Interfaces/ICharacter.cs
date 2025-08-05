using ConsoleGameXD.Enums;
using ConsoleGameXD.Structs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleGameXD.Interfaces
{
    public interface ICharacter
    {
        string Name { get; }
        int Level { get; }
        StatusEffect StatusEffect { get; set; }
        Stats CharachterStats { get; }
        
        void Heal(int amount);
        void TakeDamage(int amount);

        // добавить событие по достижению нового уровня

    }
}
