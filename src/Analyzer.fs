namespace TextAnalyzer

type AnalysisResult = {
    Counts: TextCountsResult
    Frequencies: WordFrequencyResult array
    TopWords: WordFrequencyResult array
    Readability: ReadabilityResult
}

module Analyzer =
    let analyze (text: string) =
        match Input.validateText text with
        | Error message -> Error message
        | Ok validText ->
            Ok {
                Counts = TextCounts.analyze validText
                Frequencies = WordFrequency.analyze validText
                TopWords = WordFrequency.top 10 validText
                Readability = Readability.analyze validText
            }
