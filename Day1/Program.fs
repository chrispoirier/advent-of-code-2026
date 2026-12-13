module Day1Part1

open System 
open System.IO

[<EntryPoint>]
let main argv =
    let input = System.IO.File.ReadAllLines "input"//-test"
    let threeMostFrequent = 
        input
        |> Array.groupBy id
        |> Array.map (fun (value, occurrences) -> value, occurrences.Length)
        |> Array.sortByDescending snd
        |> Array.take 3
    let result =
        threeMostFrequent
        |> Array.map (fun (value, _) -> Int32.Parse value)
        |> Array.reduce (*)
    printfn "Part 1: %d" result

    let threeLeastFrequent = 
        input
        |> Array.groupBy id
        |> Array.map (fun (value, occurrences) -> value, occurrences.Length)
        |> Array.sortBy snd
        |> Array.take 3
    let result =
        threeLeastFrequent
        |> Array.map (fun (value, _) -> Int32.Parse value)
        |> Array.reduce (*)
    printfn "Part 2: %d" result
    0