// For more information see https://aka.ms/fsharp-console-apps
open System
open System.Diagnostics
open System.Reflection
open System.Runtime.CompilerServices
open pi_approximation_csharp


type 't point = { X: 't; Y: 't }
[<MethodImpl(MethodImplOptions.NoInlining)>]
let piApproximationFunctional (numPoints: int) : float =
    let rand = Random.Shared
    let isInsideCircle (p: point<float32>) : bool =
        p.X * p.X + p.Y * p.Y <= 1.0f

    let points =
        [| for _ in 1 .. numPoints ->
             { X = rand.NextSingle(); Y = rand.NextSingle() } |]

    let insideCircleCount =
        points
        |> Seq.filter isInsideCircle
        |> Seq.length

    4.0 * float insideCircleCount / float numPoints

let piApproximationImperative numPoints =
    let rand = Random.Shared
    let mutable insideCircleCount = 0

    for _ in 1 .. numPoints do
        let x = rand.NextDouble()
        let y = rand.NextDouble()
        if x * x + y * y <= 1.0 then
            insideCircleCount <- insideCircleCount + 1

    4.0 * float insideCircleCount / float numPoints

[<EntryPoint>]
let main argv =
    let numPoints = 10000000
    let st = Stopwatch()
    for _ in 1 .. 100 do
        st.Restart()
        let piEstimateFunctional = piApproximationFunctional numPoints
        let elapsed = st.ElapsedMilliseconds
        st.Restart()
        let piEstimateImperative = piApproximationImperative numPoints
        let elapsedImperative = st.ElapsedMilliseconds
        st.Restart()
        let piEstimateCSharpFloat = Approximate.ApproxFloat(numPoints)
        let elapsedCSharpFloat = st.ElapsedMilliseconds
        st.Restart()
        let piEstimateCSharpDouble = Approximate.ApproxDouble(numPoints)
        let elapsedCSharpDouble = st.ElapsedMilliseconds
        st.Restart()
        let piEstimateCppFloat = Approximate.ApproxFloatNative(numPoints) |> float
        let elapsedCppFloat = st.ElapsedMilliseconds
        st.Restart()
        let piEstimateCppDouble = Approximate.ApproxDoubleNative(numPoints)
        let elapsedCppDouble = st.ElapsedMilliseconds
        //clear current line
        Console.SetCursorPosition(0, Console.CursorTop)
        Console.Write $"%d{numPoints} points functional: %f{piEstimateFunctional} in %d{elapsed} ms | imperative: %f{piEstimateImperative} in %d{elapsedImperative} ms | C# float: %f{piEstimateCSharpFloat} in %d{elapsedCSharpFloat} ms | C# double: %f{piEstimateCSharpDouble} in %d{elapsedCSharpDouble} ms | C++ float: %f{piEstimateCppFloat} in %d{elapsedCppFloat} ms | C++ double: %f{piEstimateCppDouble} in %d{elapsedCppDouble} ms    "
        
    0 // return an integer exit code