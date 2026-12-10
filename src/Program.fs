namespace TextAnalyzer

open System
open Avalonia
open Avalonia.Controls
open Avalonia.Themes.Fluent

module Program =
    let private startDesktop (app: Application) (_args: string array) =
        app.Styles.Add(FluentTheme()) |> ignore
        let window = TextAnalyzerWindow()
        window.Show()
        app.Run(window)

    [<EntryPoint>]
    let main args =
        AppBuilder.Configure<Application>()
            .UsePlatformDetect()
            .Start(AppBuilder.AppMainDelegate(startDesktop), args)
        0
