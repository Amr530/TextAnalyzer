namespace TextAnalyzer

open System

/// A word and the number of times it occurs.
type WordFrequencyResult = {
    Word: string
    Count: int
}

module WordFrequency =
    /// Returns frequencies sorted by count descending, then word alphabetically.
    let analyze (text: string) =
        TextCounts.words text
        |> Array.groupBy (fun word -> word.ToLowerInvariant())
        |> Array.map (fun (word, occurrences) -> { Word = word; Count = occurrences.Length })
        |> Array.sortBy (fun item -> -item.Count, item.Word)

    let top (limit: int) (text: string) =
        if limit <= 0 then [||]
        else analyze text |> Array.truncate limit
