open System.IO

let p1: seq<int> -> int =
    Seq.countBy id
    >> Seq.sortByDescending snd
    >> Seq.take 3
    >> Seq.map fst
    >> Seq.reduce (*)

let p2: seq<int> -> int =
    Seq.countBy id >> Seq.sortBy snd >> Seq.take 3 >> Seq.map fst >> Seq.reduce (*)

let input = File.ReadLines "input.txt" |> Seq.map int

printfn $"{p1 input}"
printfn $"{p2 input}"
