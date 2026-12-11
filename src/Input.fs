namespace TextAnalyzer

open System
open System.IO

module Input =
    let validateText (text: string) =
        if String.IsNullOrWhiteSpace(text) then
            Error "Please enter text or choose a non-empty .txt file."
        else
            Ok text

    let readTextFile (path: string) =
        try
            if String.IsNullOrWhiteSpace(path) then
                Error "File path cannot be empty."
            elif not (String.Equals(Path.GetExtension(path), ".txt", StringComparison.OrdinalIgnoreCase)) then
                Error "Only .txt files are supported."
            elif not (File.Exists(path)) then
                Error "The selected file does not exist."
            else
                let text = File.ReadAllText(path)
                validateText text
        with
        | :? UnauthorizedAccessException -> Error "Permission denied while reading the file."
        | :? IOException as ex -> Error $"Could not read the file: {ex.Message}"
        | ex -> Error $"Unexpected file error: {ex.Message}"
