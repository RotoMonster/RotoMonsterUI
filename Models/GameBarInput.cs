using System;
using System.Collections.Generic;

namespace RotoMonsterUI
{
    public class GameBarDay
    {
        public DateTime Date { get; set; }
        public string Opponent { get; set; }
        public bool IsAway { get; set; }
        public bool IsFinished { get; set; }
        public string Result { get; set; }
        public string ExtraHtml { get; set; }
        public string BorderColor { get; set; }
    }

    public class GameBarInput
    {
        public List<GameBarDay> Days { get; set; } = new List<GameBarDay>();
        public DateTime? CurrentDate { get; set; }
        public bool ShowOpponent { get; set; } = true;
    }
}
