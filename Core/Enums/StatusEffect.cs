using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleGameXD.Enums
{
    [Flags]
    // Класс перечисления 
    public enum StatusEffect
    {
        None = 0,

        // Buffs
        Rested,
        Regenerating,
        Invisible,
        ResistantToDamage,
        BuffedCharacteristic,

        // Debuffs
        Poisoned,
        Cursed,
        Slowed,
        Blind,
        Drained
    }
}
