module Day3

open System 
open System.IO

[<EntryPoint>]
let main argv =
    let input = System.IO.File.ReadAllLines "input"
    let grid = input |> Array.map (fun s -> s.ToCharArray())

    let visibleSquares =
        grid
        |> Array.mapi (fun row rowCells ->
            rowCells
            |> Array.indexed
            |> Array.sumBy (fun (left, cell) ->
                if cell = '#' then
                    rowCells
                    |> Array.indexed
                    |> Array.sumBy (fun (right, rightCell) ->
                        let side = right - left
                        let bottom = row + side
                        if right > left
                           && rightCell = '#'
                           && bottom < grid.Length
                           && left < grid[bottom].Length
                           && right < grid[bottom].Length
                           && grid[bottom][left] = '#'
                           && grid[bottom][right] = '#' then
                            1
                        else
                            0)
                else
                    0))
        |> Array.sum

    printfn "Part 1: %d" visibleSquares
    
    let input2 = System.IO.File.ReadAllLines "input"

    let points =
        input2
        |> Array.mapi (fun r line ->
            line.ToCharArray()
            |> Array.mapi (fun c ch -> if ch = '#' then Some (r, c) else None))
        |> Array.concat
        |> Array.choose id

    let pointSet = Collections.Generic.HashSet<int * int>(points)

    let visibleSquares2 =
        let mutable count = 0
        for (r1, c1) in points do
            for (r2, c2) in points do
                if (r1, c1) <> (r2, c2) then
                    let dr, dc = r2 - r1, c2 - c1
                    if pointSet.Contains (r2 - dc, c2 + dr)
                       && pointSet.Contains (r1 - dc, c1 + dr) then
                        count <- count + 1
        count / 4

    printfn "Part 2: %d" visibleSquares2

    0