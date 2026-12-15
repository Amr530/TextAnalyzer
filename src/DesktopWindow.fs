namespace TextAnalyzer

open System
open System.Globalization
open System.IO
open Avalonia
open Avalonia.Controls
open Avalonia.Controls.Shapes
open Avalonia.Layout
open Avalonia.Media
open Avalonia.Platform.Storage


type TextAnalyzerWindow() as this =
    inherit Window()

    let brush (hex: string) = SolidColorBrush(Color.Parse(hex)) :> IBrush
    let solid (hex: string) = SolidColorBrush(Color.Parse(hex))
    let ink = brush "#111827"
    let muted = brush "#6B7280"
    let cardBorder = brush "#E5E7EB"
    let accent = "#4F46E5"


    let inputBox = TextBox()
    let statusDot = Ellipse(Width = 9.0, Height = 9.0, Fill = solid "#10B981", VerticalAlignment = VerticalAlignment.Center)
    let statusText = TextBlock()
    let fileLabel = TextBlock(Text = "No file loaded", VerticalAlignment = VerticalAlignment.Center, Foreground = muted, FontSize = 12.5)
    let charLabel = TextBlock(Text = "0 characters • 0 words", VerticalAlignment = VerticalAlignment.Center, Foreground = muted, FontSize = 12.5)

    let wordValue = TextBlock(Text = "—", FontSize = 26.0, FontWeight = FontWeight.Bold, Foreground = ink)
    let sentenceValue = TextBlock(Text = "—", FontSize = 26.0, FontWeight = FontWeight.Bold, Foreground = ink)
    let paragraphValue = TextBlock(Text = "—", FontSize = 26.0, FontWeight = FontWeight.Bold, Foreground = ink)
    let uniqueValue = TextBlock(Text = "—", FontSize = 26.0, FontWeight = FontWeight.Bold, Foreground = ink)
    let avgSentenceValue = TextBlock(Text = "—", FontSize = 26.0, FontWeight = FontWeight.Bold, Foreground = ink)
    let longestValue = TextBlock(Text = "—", FontSize = 20.0, FontWeight = FontWeight.Bold, Foreground = ink, TextWrapping = TextWrapping.Wrap)

    let readabilityValue = TextBlock(Text = "—", FontSize = 17.0, FontWeight = FontWeight.Bold, TextWrapping = TextWrapping.Wrap)
    let readabilityHint = TextBlock(Text = "Analyse some text to see how easy it is to read.", FontSize = 12.5, Foreground = muted, TextWrapping = TextWrapping.Wrap)
    let readabilityCard =
        Border(
            Background = solid "#F3F4F6",
            CornerRadius = CornerRadius(12.0),
            Padding = Thickness(14.0, 12.0),
            Margin = Thickness(0.0, 0.0, 0.0, 4.0)
        )
    let topWordsPanel = StackPanel(Spacing = 8.0)
    let topWordsEmpty = TextBlock(Text = "Press Analyze to see the most frequent words.", FontSize = 13.0, Foreground = muted, TextWrapping = TextWrapping.Wrap)
    let searchBox =
        TextBox(
            PlaceholderText = "Search a word...",
            FontSize = 13.0,
            Width = 210.0,
            Padding = Thickness(10.0, 7.0),
            Background = Brushes.White,
            BorderBrush = cardBorder,
            BorderThickness = Thickness(1.0),
            CornerRadius = CornerRadius(8.0),
            VerticalAlignment = VerticalAlignment.Center
        )
    let frequencyCountLabel = TextBlock(Text = "", FontSize = 12.0, Foreground = muted, Margin = Thickness(0.0, 0.0, 0.0, 6.0))
    let frequencyRowsPanel = StackPanel()
    let frequencyStack = StackPanel()
    let frequencyBox = Border(Background = Brushes.White, BorderBrush = cardBorder, BorderThickness = Thickness(1.0), CornerRadius = CornerRadius(10.0), Padding = Thickness(0.0, 6.0, 0.0, 6.0), Child = frequencyStack)
    let mutable lastFrequencies: WordFrequencyResult array = [||]

    let renderFrequencyRows (filter: string) =
        frequencyRowsPanel.Children.Clear()
        let needle = filter.Trim().ToLowerInvariant()
        let shown =
            if String.IsNullOrWhiteSpace needle then lastFrequencies
            else lastFrequencies |> Array.filter (fun f -> f.Word.ToLowerInvariant().Contains(needle))
        frequencyCountLabel.Text <-
            if lastFrequencies.Length = 0 then ""
            else $"Showing {shown.Length} of {lastFrequencies.Length} words"
        if shown.Length = 0 then
            frequencyRowsPanel.Children.Add(TextBlock(Text = (if lastFrequencies.Length = 0 then "Press Analyze to see every word." else "No words match your search."), FontSize = 13.0, Foreground = muted, Margin = Thickness(12.0, 6.0))) |> ignore
        else
            let maxCount = lastFrequencies.[0].Count
            shown
            |> Array.iteri (fun i f ->
                let row = Grid(ColumnDefinitions = ColumnDefinitions("*,70,150"), Height = 28.0)
                if i % 2 = 1 then
                    row.Background <- solid "#F9FAFB"
                let word = TextBlock(Text = f.Word, FontSize = 13.0, Foreground = ink, VerticalAlignment = VerticalAlignment.Center, Margin = Thickness(12.0, 0.0, 0.0, 0.0))
                let count = TextBlock(Text = $"{f.Count}", FontSize = 13.0, FontWeight = FontWeight.SemiBold, Foreground = ink, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center)
                let barWidth = 10.0 + (float f.Count / float (max 1 maxCount)) * 110.0
                let bar =
                    Border(
                        Background = solid accent,
                        CornerRadius = CornerRadius(4.0),
                        Height = 8.0,
                        Width = barWidth,
                        HorizontalAlignment = HorizontalAlignment.Left,
                        VerticalAlignment = VerticalAlignment.Center,
                        Margin = Thickness(12.0, 0.0, 12.0, 0.0)
                    )
                Grid.SetColumn(word, 0)
                Grid.SetColumn(count, 1)
                Grid.SetColumn(bar, 2)
                row.Children.Add(word) |> ignore
                row.Children.Add(count) |> ignore
                row.Children.Add(bar) |> ignore
                frequencyRowsPanel.Children.Add(row) |> ignore)

    let makeButton (label: string) (bg: IBrush) (fg: IBrush) (border: IBrush) =
        let button = Button()
        button.Content <- label
        button.Background <- bg
        button.Foreground <- fg
        button.BorderBrush <- border
        button.BorderThickness <- Thickness(1.0)
        button.CornerRadius <- CornerRadius(9.0)
        button.Padding <- Thickness(16.0, 9.0)
        button.FontSize <- 13.5
        button.FontWeight <- FontWeight.SemiBold
        button

    let heading text size =
        let block = TextBlock()
        block.Text <- text
        block.FontSize <- size
        block.FontWeight <- FontWeight.Bold
        block.Foreground <- ink
        block.Margin <- Thickness(0.0, 14.0, 0.0, 8.0)
        block

    let statCard (accentHex: string) (label: string) (value: TextBlock) =
        let dot = Ellipse(Width = 9.0, Height = 9.0, Fill = solid accentHex, VerticalAlignment = VerticalAlignment.Center)
        let labelRow = StackPanel(Orientation = Orientation.Horizontal, Spacing = 7.0)
        labelRow.Children.Add(dot) |> ignore
        labelRow.Children.Add(TextBlock(Text = label.ToUpperInvariant(), FontSize = 11.0, FontWeight = FontWeight.SemiBold, Foreground = muted, VerticalAlignment = VerticalAlignment.Center)) |> ignore
        let stack = StackPanel(Spacing = 4.0)
        stack.Children.Add(labelRow) |> ignore
        stack.Children.Add(value) |> ignore
        Border(
            Background = Brushes.White,
            BorderBrush = cardBorder,
            BorderThickness = Thickness(1.0),
            CornerRadius = CornerRadius(12.0),
            Padding = Thickness(14.0, 12.0),
            Margin = Thickness(0.0, 0.0, 8.0, 8.0),
            MinWidth = 150.0,
            Child = stack
        )
        :> Control

    let barColors =
        [| "#4F46E5"; "#0EA5E9"; "#10B981"; "#F59E0B"; "#EC4899"
           "#8B5CF6"; "#14B8A6"; "#F97316"; "#06B6D4"; "#6366F1" |]

    let resetResults () =
        for v in [ wordValue; sentenceValue; paragraphValue; uniqueValue; avgSentenceValue ] do
            v.Text <- "—"
        longestValue.Text <- "—"
        readabilityValue.Text <- "—"
        readabilityValue.Foreground <- ink
        readabilityHint.Text <- "Analyse some text to see how easy it is to read."
        readabilityHint.Foreground <- muted
        readabilityCard.Background <- solid "#F3F4F6"
        topWordsPanel.Children.Clear()
        topWordsPanel.Children.Add(topWordsEmpty) |> ignore
        lastFrequencies <- [||]
        searchBox.Text <- ""
        renderFrequencyRows ""

    let renderResults text =
        match Analyzer.analyze text with
        | Error message ->
            statusText.Text <- message
            resetResults ()
        | Ok result ->
            statusText.Text <- "Analysis complete."
            wordValue.Text <- $"{result.Counts.Words}"
            sentenceValue.Text <- $"{result.Counts.Sentences}"
            paragraphValue.Text <- $"{result.Counts.Paragraphs}"
            uniqueValue.Text <- $"{result.Frequencies.Length}"
            let average = result.Readability.AverageWordsPerSentence
            avgSentenceValue.Text <- average.ToString("F2", CultureInfo.InvariantCulture)
            longestValue.Text <-
                if result.Frequencies.Length = 0 then "—"
                else result.Frequencies |> Array.maxBy (fun f -> f.Word.Length) |> fun f -> f.Word
            readabilityValue.Text <- result.Readability.Description
            let avgText = average.ToString("F2", CultureInfo.InvariantCulture)
            readabilityHint.Text <- $"Average words per sentence: {avgText}"
            let bg, fg =
                if average < 15.0 then "#DCFCE7", "#166534"
                elif average < 25.0 then "#DBEAFE", "#1E40AF"
                else "#FFEDD5", "#9A3412"
            readabilityCard.Background <- solid bg
            readabilityValue.Foreground <- brush fg
            readabilityHint.Foreground <- brush fg
            // Real bar chart for the top 10 words.
            topWordsPanel.Children.Clear()
            let maxCount =
                if result.TopWords.Length = 0 then 1
                else result.TopWords.[0].Count
            if result.TopWords.Length = 0 then
                topWordsPanel.Children.Add(topWordsEmpty) |> ignore
            else
                result.TopWords
                |> Array.iteri (fun i f ->
                    let row = Grid(ColumnDefinitions = ColumnDefinitions("28,120,*,44"))
                    let rank = TextBlock(Text = $"{i + 1}.", FontSize = 13.0, Foreground = muted, VerticalAlignment = VerticalAlignment.Center)
                    let word = TextBlock(Text = f.Word, FontSize = 13.5, FontWeight = FontWeight.SemiBold, Foreground = ink, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis)
                    let barWidth = 22.0 + (float f.Count / float maxCount) * 190.0
                    let bar =
                        Border(
                            Background = solid barColors.[i % barColors.Length],
                            CornerRadius = CornerRadius(5.0),
                            Height = 11.0,
                            Width = barWidth,
                            HorizontalAlignment = HorizontalAlignment.Left,
                            VerticalAlignment = VerticalAlignment.Center
                        )
                    let count = TextBlock(Text = $"{f.Count}", FontSize = 13.0, FontWeight = FontWeight.Bold, Foreground = ink, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center)
                    Grid.SetColumn(rank, 0)
                    Grid.SetColumn(word, 1)
                    Grid.SetColumn(bar, 2)
                    Grid.SetColumn(count, 3)
                    row.Children.Add(rank) |> ignore
                    row.Children.Add(word) |> ignore
                    row.Children.Add(bar) |> ignore
                    row.Children.Add(count) |> ignore
                    topWordsPanel.Children.Add(row) |> ignore)
            lastFrequencies <- result.Frequencies
            searchBox.Text <- ""
            renderFrequencyRows ""

    let findSampleFile () =
        let candidates = [ "samples/sample.txt"; "sample.txt" ]
        let rec walkUp (dir: string) (depth: int) =
            if depth <= 0 || String.IsNullOrEmpty dir then
                None
            else
                match candidates |> List.tryPick (fun rel ->
                    let p = Path.Combine(dir, rel)
                    if File.Exists p then Some p else None) with
                | Some p -> Some p
                | None ->
                    match Directory.GetParent(dir) with
                    | null -> None
                    | parent -> walkUp parent.FullName (depth - 1)
        [ Environment.CurrentDirectory; AppContext.BaseDirectory ]
        |> List.tryPick (fun d -> walkUp d 5)

    let loadSample () =
        match findSampleFile () with
        | None -> statusText.Text <- "samples/sample.txt not found — make sure it is next to the project folder."
        | Some path ->
            match Input.readTextFile path with
            | Error message -> statusText.Text <- message
            | Ok text ->
                inputBox.Text <- text
                fileLabel.Text <- "Loaded: sample.txt"
                statusText.Text <- $"Loaded sample.txt ({text.Length} characters)."
                renderResults text

    do
        this.Title <- "Text Analyzer"
        this.Width <- 1180.0
        this.Height <- 760.0
        this.MinWidth <- 960.0
        this.MinHeight <- 600.0
        this.WindowStartupLocation <- WindowStartupLocation.CenterScreen
        this.Background <- brush "#F4F5FA"

        // Header band — only the title "Text Analyzer", nothing else.
        let header =
            Border(
                Background = brush accent,
                Padding = Thickness(20.0, 14.0),
                Child = TextBlock(Text = "Text Analyzer", FontSize = 24.0, FontWeight = FontWeight.Bold, Foreground = Brushes.White)
            )

        let loadButton = makeButton "Open .txt file" Brushes.White (brush accent) (brush accent)
        let sampleButton = makeButton "Load sample" Brushes.White ink cardBorder
        let analyzeButton = makeButton "Analyze" (brush accent) Brushes.White (brush accent)
        let clearButton = makeButton "Clear" Brushes.White ink cardBorder

        inputBox.AcceptsReturn <- true
        inputBox.TextWrapping <- TextWrapping.Wrap

        inputBox.MinHeight <- 180.0
        inputBox.VerticalAlignment <- VerticalAlignment.Stretch
        inputBox.PlaceholderText <- "Type or paste text here..."
        inputBox.VerticalContentAlignment <- VerticalAlignment.Top
        inputBox.FontSize <- 14.5
        inputBox.Background <- solid "#F9FAFB"
        inputBox.BorderThickness <- Thickness(0.0)
        inputBox.CornerRadius <- CornerRadius(10.0)
        inputBox.Padding <- Thickness(12.0)

        statusText.FontSize <- 12.5
        statusText.Foreground <- ink
        statusText.VerticalAlignment <- VerticalAlignment.Center
        statusText.Margin <- Thickness(8.0, 0.0, 0.0, 0.0)
        statusText.Text <- "Ready. Type text or load a .txt file."

        inputBox.TextChanged.Add(fun _ ->
            let text = inputBox.Text |> Option.ofObj |> Option.defaultValue ""
            let words = TextCounts.words text |> Array.length
            charLabel.Text <- $"{text.Length} characters • {words} words")

        let toolbar = StackPanel(Orientation = Orientation.Horizontal, Spacing = 8.0, Margin = Thickness(20.0, 14.0, 20.0, 6.0))
        for c in [ loadButton :> Control; sampleButton :> Control; analyzeButton :> Control; clearButton :> Control ] do
            toolbar.Children.Add(c) |> ignore
        let toolbarInfo = StackPanel(Orientation = Orientation.Horizontal, Spacing = 16.0, Margin = Thickness(16.0, 0.0, 0.0, 0.0), VerticalAlignment = VerticalAlignment.Center)
        toolbarInfo.Children.Add(fileLabel) |> ignore
        toolbarInfo.Children.Add(charLabel) |> ignore
        toolbar.Children.Add(toolbarInfo) |> ignore

        let inputHead = StackPanel(Spacing = 1.0, Margin = Thickness(2.0, 0.0, 0.0, 10.0))
        inputHead.Children.Add(TextBlock(Text = "Your text", FontSize = 15.0, FontWeight = FontWeight.Bold, Foreground = ink)) |> ignore
        inputHead.Children.Add(TextBlock(Text = "Type, paste, or load a file", FontSize = 12.0, Foreground = muted)) |> ignore
        let tipText = TextBlock(Text = "Tip: try “Load sample”, then Analyze.", FontSize = 12.0, Foreground = muted, Margin = Thickness(2.0, 10.0, 0.0, 0.0), TextWrapping = TextWrapping.Wrap)
        let leftInner = Grid(RowDefinitions = RowDefinitions("Auto,*,Auto"), Margin = Thickness(16.0))
        Grid.SetRow(inputHead, 0)
        Grid.SetRow(inputBox, 1)
        Grid.SetRow(tipText, 2)
        leftInner.Children.Add(inputHead) |> ignore
        leftInner.Children.Add(inputBox) |> ignore
        leftInner.Children.Add(tipText) |> ignore
        let leftCard = Border(Background = Brushes.White, BorderBrush = cardBorder, BorderThickness = Thickness(1.0), CornerRadius = CornerRadius(14.0), Margin = Thickness(20.0, 8.0, 8.0, 14.0), Child = leftInner)

        let readabilityStack = StackPanel(Spacing = 3.0)
        readabilityStack.Children.Add(TextBlock(Text = "READABILITY", FontSize = 11.0, FontWeight = FontWeight.SemiBold, Foreground = muted)) |> ignore
        readabilityStack.Children.Add(readabilityValue) |> ignore
        readabilityStack.Children.Add(readabilityHint) |> ignore
        readabilityCard.Child <- readabilityStack
        topWordsPanel.Children.Add(topWordsEmpty) |> ignore

        let freqHeader = Grid(ColumnDefinitions = ColumnDefinitions("*,70,150"))
        let headWord = TextBlock(Text = "WORD", FontSize = 11.0, FontWeight = FontWeight.SemiBold, Foreground = muted, VerticalAlignment = VerticalAlignment.Center, Margin = Thickness(12.0, 0.0, 0.0, 0.0))
        let headCount = TextBlock(Text = "COUNT", FontSize = 11.0, FontWeight = FontWeight.SemiBold, Foreground = muted, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center)
        let headShare = TextBlock(Text = "SHARE", FontSize = 11.0, FontWeight = FontWeight.SemiBold, Foreground = muted, VerticalAlignment = VerticalAlignment.Center, Margin = Thickness(12.0, 0.0, 0.0, 0.0))
        Grid.SetColumn(headWord, 0)
        Grid.SetColumn(headCount, 1)
        Grid.SetColumn(headShare, 2)
        freqHeader.Children.Add(headWord) |> ignore
        freqHeader.Children.Add(headCount) |> ignore
        freqHeader.Children.Add(headShare) |> ignore
        frequencyStack.Children.Add(freqHeader) |> ignore
        frequencyStack.Children.Add(frequencyRowsPanel) |> ignore
        renderFrequencyRows ""
        searchBox.TextChanged.Add(fun _ ->
            renderFrequencyRows (searchBox.Text |> Option.ofObj |> Option.defaultValue ""))

        let statsPanel = WrapPanel()
        for card in
            [ statCard "#4F46E5" "Words" wordValue
              statCard "#0EA5E9" "Sentences" sentenceValue
              statCard "#F59E0B" "Paragraphs" paragraphValue
              statCard "#8B5CF6" "Unique words" uniqueValue
              statCard "#EC4899" "Avg. sentence length" avgSentenceValue
              statCard "#F97316" "Longest word" longestValue ] do
            statsPanel.Children.Add(card) |> ignore

        let resultsPanel = StackPanel(Margin = Thickness(8.0, 0.0, 20.0, 14.0))
        resultsPanel.Children.Add(heading "Results at a glance" 15.0) |> ignore
        resultsPanel.Children.Add(statsPanel) |> ignore
        resultsPanel.Children.Add(heading "Readability" 15.0) |> ignore
        resultsPanel.Children.Add(readabilityCard) |> ignore
        resultsPanel.Children.Add(heading "Top 10 most frequent words" 15.0) |> ignore
        resultsPanel.Children.Add(TextBlock(Text = "Longer bar = used more often.", FontSize = 12.0, Foreground = muted, Margin = Thickness(0.0, 0.0, 0.0, 8.0), TextWrapping = TextWrapping.Wrap)) |> ignore
        resultsPanel.Children.Add(topWordsPanel) |> ignore
        let freqTitleRow = Grid(ColumnDefinitions = ColumnDefinitions("*,Auto"), Margin = Thickness(0.0, 14.0, 0.0, 8.0))
        let freqTitle = TextBlock(Text = "All words by frequency", FontSize = 15.0, FontWeight = FontWeight.Bold, Foreground = ink, VerticalAlignment = VerticalAlignment.Center)
        Grid.SetColumn(freqTitle, 0)
        Grid.SetColumn(searchBox, 1)
        freqTitleRow.Children.Add(freqTitle) |> ignore
        freqTitleRow.Children.Add(searchBox) |> ignore
        resultsPanel.Children.Add(freqTitleRow) |> ignore
        resultsPanel.Children.Add(frequencyCountLabel) |> ignore
        resultsPanel.Children.Add(frequencyBox) |> ignore

        let mainGrid = Grid(ColumnDefinitions = ColumnDefinitions("*,1.08*"), Background = brush "#F4F5FA")

        let rightScroll = ScrollViewer(Content = resultsPanel, Margin = Thickness(0.0, 8.0, 0.0, 0.0))
        Grid.SetColumn(leftCard, 0)
        Grid.SetColumn(rightScroll, 1)
        mainGrid.Children.Add(leftCard) |> ignore
        mainGrid.Children.Add(rightScroll) |> ignore

        let statusRow = StackPanel(Orientation = Orientation.Horizontal, Margin = Thickness(20.0, 8.0))
        statusRow.Children.Add(statusDot) |> ignore
        statusRow.Children.Add(statusText) |> ignore
        let statusBar = Border(Background = Brushes.White, BorderBrush = cardBorder, BorderThickness = Thickness(0.0, 1.0, 0.0, 0.0), Child = statusRow)

        let rootGrid = Grid(RowDefinitions = RowDefinitions("Auto,Auto,*,Auto"), Background = brush "#F4F5FA")
        Grid.SetRow(header, 0)
        Grid.SetRow(toolbar, 1)
        Grid.SetRow(mainGrid, 2)
        Grid.SetRow(statusBar, 3)
        rootGrid.Children.Add(header) |> ignore
        rootGrid.Children.Add(toolbar) |> ignore
        rootGrid.Children.Add(mainGrid) |> ignore
        rootGrid.Children.Add(statusBar) |> ignore
        this.Content <- rootGrid

        analyzeButton.Click.Add(fun _ -> renderResults inputBox.Text)

        clearButton.Click.Add(fun _ ->
            inputBox.Text <- ""
            fileLabel.Text <- "No file loaded"
            statusText.Text <- "Cleared. Ready."
            resetResults ())

        sampleButton.Click.Add(fun _ -> loadSample ())

        loadButton.Click.Add(fun _ ->
            let options = FilePickerOpenOptions()
            options.Title <- "Open a text file"
            options.AllowMultiple <- false
            let fileType = FilePickerFileType("Text files")
            fileType.Patterns <- [| "*.txt" |]
            options.FileTypeFilter <- [| fileType |]
            Async.StartImmediate(async {
                try
                    let! files = this.StorageProvider.OpenFilePickerAsync(options) |> Async.AwaitTask
                    if files.Count > 0 then
                        let selected = files[0]
                        if not (selected.Name.EndsWith(".txt", StringComparison.OrdinalIgnoreCase)) then
                            statusText.Text <- "Only .txt files are supported."
                        else
                            let! stream = selected.OpenReadAsync() |> Async.AwaitTask
                            use reader = new StreamReader(stream)
                            let! text = reader.ReadToEndAsync() |> Async.AwaitTask
                            match Input.validateText text with
                            | Error message -> statusText.Text <- message
                            | Ok validText ->
                                inputBox.Text <- validText
                                fileLabel.Text <- $"Loaded: {selected.Name}"
                                statusText.Text <- $"Loaded: {selected.Name}"
                                renderResults validText
                with ex -> statusText.Text <- $"Could not open file: {ex.Message}"
            }))
