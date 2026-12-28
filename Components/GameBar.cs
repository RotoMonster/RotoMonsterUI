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
                var tipId = "gb-" + Guid.NewGuid().ToString("N");

                var cell = new HtmlTag("span").AddClass("game-bar-cell").AddClass("bm-tooltip-trigger").Attr("data-bm-tooltip", tipId);
                if (!hasGame) cell.AddClass("game-bar-cell--empty");
                if (hasGame && day.IsFinished) cell.AddClass("game-bar-cell--finished");
                if (isCurrent) cell.AddClass("game-bar-cell--current");
                if (!string.IsNullOrWhiteSpace(day.BorderColor))
                {
                    var bc = day.BorderColor.Trim();
                    if (System.Text.RegularExpressions.Regex.IsMatch(bc, "^([0-9A-Fa-f]{3}|[0-9A-Fa-f]{6})$")) bc = "#" + bc;
                    cell.AddClass("game-bar-cell--bordered");
                    cell.Attr("style", "border-color:" + bc + ";box-shadow:inset 0 0 0 1px " + bc + ";");
                }

                cell.Append(new HtmlTag("span").AddClass("game-bar-dow").Text(day.Date.ToString("ddd", CultureInfo.InvariantCulture)));
                if (hasGame && _input.ShowOpponent)
                    cell.Append(new HtmlTag("span").AddClass("game-bar-opp").Text((day.IsAway ? "@ " : "vs ") + day.Opponent));
                if (!string.IsNullOrEmpty(day.ExtraHtml))
                    cell.Append(new HtmlTag("span").AddClass("game-bar-extra").AppendHtml(day.ExtraHtml));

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

                var wrap = new HtmlTag("span").AddClass("bm-tooltip-wrap");
                wrap.Append(cell);
                wrap.Append(new HtmlTag("div").AddClass("bm-tooltip-content").Id(tipId).Attr("role", "tooltip").Text(tip));
                bar.Append(wrap);
            }

            return bar;
        }
    }
}
