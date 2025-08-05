using ConsoleGameXD.Interfaces;
using ConsoleGameXD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleGameXD.Events
{
    public class ItemEventArgs : EventArgs
    {
        public IItem Item { get; }

        public ItemEventArgs(IItem item) => Item = item;

    }
}
