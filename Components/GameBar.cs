using System;
using System.Globalization;
using HtmlTags;

namespace RotoMonsterUI
{
    public class GameBar
    {
        private readonly GameBarInput _input;

        public GameBar(GameBarInput input)
        {
            _input = input ?? new GameBarInput();
        }

        public string Render()
        {
            return RenderTag().ToString();
        }

        public HtmlTag RenderTag()
        {
            var bar = new HtmlTag("div").AddClass("game-bar");
            if (_input.Days == null || _input.Days.Count == 0)
                return bar;

            foreach (var day in _input.Days)
            {
                var hasGame = !string.IsNullOrEmpty(day.Opponent);
                var isCurrent = _input.CurrentDate.HasValue && day.Date.Date == _input.CurrentDate.Value.Date;

                var cell = new HtmlTag("span").AddClass("game-bar-cell");
                if (!hasGame) cell.AddClass("game-bar-cell--empty");
                if (hasGame && day.IsFinished) cell.AddClass("game-bar-cell--finished");
                if (isCurrent) cell.AddClass("game-bar-cell--current");

                cell.Append(new HtmlTag("span").AddClass("game-bar-dow").Text(day.Date.ToString("ddd", CultureInfo.InvariantCulture)));
                if (hasGame)
                    cell.Append(new HtmlTag("span").AddClass("game-bar-opp").Text((day.IsAway ? "@ " : "vs ") + day.Opponent));

                var tip = day.Date.ToString("ddd, MMM d", CultureInfo.InvariantCulture);
                if (hasGame)
                {
                    tip += (day.IsAway ? " at " : " vs ") + day.Opponent;
                    if (!string.IsNullOrEmpty(day.Result)) tip += " (" + day.Result + ")";
                }
                else
                {
                    tip += " · no game";
                }

                bar.Append(CustomTooltip.Wrap(cell, tip, TooltipPlacement.Above));
            }

            return bar;
        }
    }
}
