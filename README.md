# Text Analyzer

A desktop application built with **F#** and **Avalonia UI** for analyzing text entered in the app or loaded from a `.txt` file. It reports basic text statistics, word frequencies, and a simple readability estimate.

## Features

- Enter or paste text directly into the application.
- Open a UTF-8 `.txt` file for analysis.
- Count words, sentences, and paragraphs.
- Show the number of unique words and the longest word.
- Calculate case-insensitive word frequencies, sorted by frequency (descending) and then alphabetically; display the top 10 words as a chart.
- Search the full word-frequency list.
- Estimate readability using average words per sentence, with a descriptive hint.
- Update the live character and word counts while editing.
- Validate empty input and report file-reading errors.

## Requirements

- [.NET SDK 10.0](https://dotnet.microsoft.com/download/dotnet/10.0)
- A desktop environment supported by Avalonia for launching the graphical application

## Run the application

From the repository root, run:

```bash
dotnet run --project src/TextAnalyzer.fsproj
```

Alternatively, change into the `src` directory and run:

```bash
cd src
dotnet run
```

The first run restores the NuGet dependencies. To build without launching the application:

```bash
dotnet build src/TextAnalyzer.fsproj
```

## Using the app

1. Type or paste text into the input area, or use the file-open control to select a `.txt` file.
2. Select **Analyze** to calculate the statistics.
3. Review the count cards, readability summary, top-words chart, and full frequency list. Use the frequency search field to filter words.

Two example inputs are included in [`samples/`](samples/): `sample.txt` and `sample-bad-readability.txt`.

## How the analysis works

- **Words:** Unicode letters and numbers are recognized; internal straight or curly apostrophes are allowed (for example, `don't`). Word-frequency matching is case-insensitive.
- **Sentences:** Segments are separated using common Western and Arabic sentence-ending punctuation (including `.`, `!`, `?`, and `؟`) and CJK punctuation.
- **Paragraphs:** Non-empty text blocks separated by blank lines are counted.
- **Readability:** The app calculates the average number of words per detected sentence. Averages below 15 are described as shorter, 15 to under 25 as moderate, and 25 or more as longer. This is a simple heuristic, not a full linguistic readability score.

The analysis modules are separated into `Input.fs`, `TextCounts.fs`, `WordFrequency.fs`, `Readability.fs`, and `Analyzer.fs`. The Avalonia desktop interface is implemented in `DesktopWindow.fs`, with the application entry point in `Program.fs`.

## Technology

- F# / .NET 10
- Avalonia 12 with the Fluent theme
- .NET `System.IO` for text-file handling

## Project structure

```text
TextAnalyzer/
├── samples/
│   ├── sample.txt
│   └── sample-bad-readability.txt
└── src/
    ├── Analyzer.fs
    ├── DesktopWindow.fs
    ├── Input.fs
    ├── Program.fs
    ├── Readability.fs
    ├── TextAnalyzer.fsproj
    ├── TextCounts.fs
    └── WordFrequency.fs
```
