using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleGameXD.Interfaces
{
    public interface IBattleService
    {
        /// <summary>
        /// возвращает true, если боец победил
        /// </summary>
        /// <param name="p1"></param>
        /// <param name="p2"></param>
        /// <returns></returns>
        bool Fight(ICharacter p1, ICharacter p2);
    }
}
