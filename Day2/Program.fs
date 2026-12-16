module Day2

open System 
open System.IO

[<EntryPoint>]
let main argv =
    let order = ['r'; 'o'; 'y'; 'g'; 'b'; 'v']
    let input = System.IO.File.ReadAllLines "input"//2-test4"
    let chars = input.[0] |> Seq.toArray

    let nextPosition currentPosition char =
        let position = order |> List.findIndex (fun c -> c = char)
        if position <= currentPosition then
            position + 6
        else
            position

    let totalPosition =
        chars
        |> Array.fold (fun (currentPosition, total) char ->
            let nextPos = nextPosition currentPosition char
            (nextPos % 6, total + nextPos - currentPosition)
        ) (0, 0)
        |> snd

    printfn "Part 1: %d" totalPosition

    let charCount =
        chars
        |> Array.fold (fun counts char ->
            let index = order |> List.findIndex (fun c -> c = char)
            counts |> Array.mapi (fun i count -> if i = index then count + 1 else count)
        ) (Array.create order.Length 0)

    let totalr = charCount[0] * 6
    let totalPositionReverse =
        charCount
        |> Array.indexed
        |> Array.rev
        |> Array.fold (fun (previousPosition, total) (position, count) ->
            if count = 0 || position = 0 then
                (previousPosition, total)
            else
                let nextPosition =
                    if position <= previousPosition then
                        position + 6
                    else
                        position
                let distance = nextPosition - previousPosition
                (position, total + distance + (count - 1) * 6)
        ) (0, totalr)
        |> snd

    printfn "Part 2: %d" totalPositionReverse

    0