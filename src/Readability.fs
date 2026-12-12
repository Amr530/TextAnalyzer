namespace TextAnalyzer

/// Descriptive readability metrics; average sentence length is measured in words.
type ReadabilityResult = {
    AverageWordsPerSentence: float
    Description: string
}

module Readability =
    let analyze (text: string) =
        let sentenceList = TextCounts.sentences text
        let sentenceCount = sentenceList.Length
        let average =
            if sentenceCount = 0 then 0.0
            else sentenceList |> Array.averageBy (fun sentence -> float (TextCounts.words sentence |> Array.length))

        let description =
            if sentenceCount = 0 then "Not enough text to estimate readability."
            elif average < 15.0 then "Shorter sentences — generally easier to read."
            elif average < 25.0 then "Moderate sentence length."
            else "Longer sentences — consider simplifying for readability."

        { AverageWordsPerSentence = average; Description = description }
