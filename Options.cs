using System;
using System.Collections.Generic;

namespace DemonKingSwarn.utils.fzf.Options
{
    public enum Algorithm
    {
        V1,
        V2
    }

    public enum TiebreakSetting
    {
        Length,
        Begin,
        End,
        Index
    }

    public enum Layout
    {
        Default,
        Reverse,
        ReverseList
    }

    public enum BorderStyle
    {
        Rounded,
        Sharp,
        Horizontal,
        Vertical,
        Top,
        Bottom,
        Left,
        Right,
        None
    }

    public enum InfoStyle
    {
        Default,
        Inline,
        Hidden
    }

    public static class FzfOptions
    {
        public static List<string> GetOpts(
            bool extended = true,
            bool matchExact = false,
            bool caseInsensitive = true,
            bool normaliseLiterals = true,
            Algorithm algoType = Algorithm.V2,
            string fieldIndexExpressions = null,
            string withFieldIndexExpressions = null,
            string delimiter = null,
            bool disableSearch = false,
            bool sortResults = true,
            bool reverseResults = false,
            TiebreakSetting? tiebreakSettings = null,
            bool multi = false,
            bool mouse = true,
            string keybinds = null,
            bool cycle = false,
            bool keepRight = false,
            int? scrollOffLines = null,
            bool disableHorizontalScroll = false,
            bool filepathWord = false,
            string jumpLabels = null,
            string height = null,
            string minimumHeight = null,
            Layout? layout = null,
            bool reversedLayout = false,
            BorderStyle? borderStyle = null,
            bool onlyAsciiBorders = false,
            string margin = null,
            string padding = null,
            InfoStyle? infoStyle = null,
            bool hideInfo = false,
            string promptString = null,
            string pointerString = null,
            string selectedString = null,
            string header = null,
            int? headerLines = null,
            bool headerFirst = false,
            bool ansi = false,
            int? tabCharacterNumber = null,
            string color = null,
            bool boldOff = false,
            bool useBlackBackground = false,
            string historyFile = null,
            int? historySize = null,
            string preview = null,
            string previewWindowSettings = null,
            string query = null,
            bool selectFirst = false,
            bool exitWhenEmpty = false,
            string filterMode = null,
            bool printQuery = false,
            string expectKeys = null,
            bool read0 = false,
            bool print0 = false,
            bool clearScreen = true,
            bool sync = false
        )
        {
            var opts = new List<string>();

            opts.Add(extended ? "-x" : "+x");
            if (matchExact) opts.Add("-e");
            opts.Add(caseInsensitive ? "-i" : "+i");
            if (!normaliseLiterals) opts.Add("--literals");

            opts.Add($"--algo={algoType.ToString().ToLower()}");

            if (fieldIndexExpressions != null) opts.Add($"-n={fieldIndexExpressions}");
            if (withFieldIndexExpressions != null) opts.Add($"--with-nth={withFieldIndexExpressions}");
            if (delimiter != null) opts.Add($"-d={delimiter}");
            if (disableSearch) opts.Add("--disabled");
            if (!sortResults) opts.Add("+s");
            if (reverseResults) opts.Add("--tac");
            if (tiebreakSettings.HasValue) opts.Add($"--tiebreak={tiebreakSettings.Value.ToString().ToLower()}");
            if (multi) opts.Add("-m");
            if (!mouse) opts.Add("--no-mouse");
            if (keybinds != null) opts.Add($"--bind={keybinds}");
            if (cycle) opts.Add("--cycle");
            if (keepRight) opts.Add("--keep-right");
            if (scrollOffLines.HasValue) opts.Add($"--scroll-off={scrollOffLines.Value}");
            if (disableHorizontalScroll) opts.Add("--no-hscroll");
            if (filepathWord) opts.Add("--filepath-word");
            if (jumpLabels != null) opts.Add($"--jump-labels={jumpLabels}");
            if (height != null) opts.Add($"--height={height}");
            if (minimumHeight != null) opts.Add($"--min-height={minimumHeight}");
            if (layout.HasValue) opts.Add($"--layout={layout.Value.ToString().ToLower().Replace("reverselist", "reverse-list")}");
            if (reversedLayout) opts.Add("--reverse");
            if (borderStyle.HasValue) opts.Add($"--border={borderStyle.Value.ToString().ToLower()}");
            if (onlyAsciiBorders) opts.Add("--no-unicode");
            if (margin != null) opts.Add($"--margin={margin}");
            if (padding != null) opts.Add($"--padding={padding}");
            if (infoStyle.HasValue) opts.Add($"--info={infoStyle.Value.ToString().ToLower()}");
            if (hideInfo) opts.Add("--no-info");
            if (promptString != null) opts.Add($"--prompt={promptString}");
            if (pointerString != null) opts.Add($"--pointer={pointerString}");
            if (selectedString != null) opts.Add($"--selected={selectedString}");
            if (header != null) opts.Add($"--header={header}");
            if (headerLines.HasValue) opts.Add($"--header-lines={headerLines.Value}");
            if (headerFirst) opts.Add("--header-first");
            if (ansi) opts.Add("--ansi");
            if (tabCharacterNumber.HasValue) opts.Add($"--tabstop={tabCharacterNumber.Value}");
            if (color != null) opts.Add($"--color={color}");
            if (boldOff) opts.Add("--no-bold");
            if (useBlackBackground) opts.Add("--black");
            if (historyFile != null) opts.Add($"--history-file={historyFile}");
            if (historySize.HasValue) opts.Add($"--history-size={historySize.Value}");
            if (preview != null) opts.Add($"--preview={preview}");
            if (previewWindowSettings != null) opts.Add($"--preview-window={previewWindowSettings}");
            if (query != null) opts.Add($"--query={query}");
            if (selectFirst) opts.Add("-1");
            if (exitWhenEmpty) opts.Add("-0");
            if (filterMode != null) opts.Add($"--filter={filterMode}");
            if (printQuery) opts.Add("--print-query");
            if (expectKeys != null) opts.Add($"--expect={expectKeys}");
            if (read0) opts.Add("--read0");
            if (print0) opts.Add("--print0");
            if (!clearScreen) opts.Add("--no-clear");
            if (sync) opts.Add("--sync");

            return opts;
        }
    }
}

