module Day4

open System
open System.IO

let fitsPeriod (barcode: string) (p: int) =
    let seen = Array.create p '?'
    barcode
    |> Seq.indexed
    |> Seq.forall (fun (i, c) ->
        if c = '?' then true
        else
            let slot = i % p
            if seen[slot] = '?' then
                seen[slot] <- c
                true
            else
                seen[slot] = c)

let minInstructions (barcode: string) =
    seq { 1 .. barcode.Length } |> Seq.find (fitsPeriod barcode)

[<EntryPoint>]
let main argv =
    let input =
        File.ReadAllLines "input"
        |> Array.map (fun s -> s.Trim())
        |> Array.filter (fun s -> s <> "")

    let total = input |> Array.sumBy minInstructions
    printfn "Part 1: %d" total

    let combined = String.Concat input
    printfn "Part 2: %d" (minInstructions combined)

    0
