namespace TextAnalyzer

open System
open System.Text.RegularExpressions

/// Counts produced by the basic text-structure analysis.
type TextCountsResult = {
    Words: int
    Sentences: int
    Paragraphs: int
}

module TextCounts =
    let private wordPattern = Regex(@"[\p{L}\p{N}]+(?:['’][\p{L}\p{N}]+)*", RegexOptions.Compiled)
    let private sentencePattern = Regex(@"[^.!?؟。！？]+(?:[.!?؟。！？]+|$)", RegexOptions.Compiled)

    let words (text: string) =
        if String.IsNullOrWhiteSpace(text) then [||]
        else wordPattern.Matches(text) |> Seq.cast<Match> |> Seq.map (fun m -> m.Value) |> Seq.toArray

    let sentences (text: string) =
        if String.IsNullOrWhiteSpace(text) then [||]
        else
            sentencePattern.Matches(text)
            |> Seq.cast<Match>
            |> Seq.map (fun m -> m.Value.Trim())
            |> Seq.filter (String.IsNullOrWhiteSpace >> not)
            |> Seq.toArray

    let paragraphs (text: string) =
        if String.IsNullOrWhiteSpace(text) then [||]
        else
            Regex.Split(text.Trim(), @"\r?\n\s*\r?\n")
            |> Array.map (fun p -> p.Trim())
            |> Array.filter (String.IsNullOrWhiteSpace >> not)

    let analyze (text: string) = {
        Words = words text |> Array.length
        Sentences = sentences text |> Array.length
        Paragraphs = paragraphs text |> Array.length
    }
