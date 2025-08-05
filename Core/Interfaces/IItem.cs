using ConsoleGameXD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleGameXD.Interfaces
{
    public interface IItem
    {
        string Name { get; }
        string Type { get; }

        void Use(ICharacter character);
    }
}
