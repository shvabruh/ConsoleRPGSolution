using System;

namespace ConsoleGameXD.Events
{
    public class LevelUpEventArgs: EventArgs
    {
        public int NewLevel;

        public LevelUpEventArgs(object sender, int level) => NewLevel = level;

    }
}
