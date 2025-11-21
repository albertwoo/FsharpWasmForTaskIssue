#nowarn "0020"

open System
open System.Threading.Tasks
open Microsoft.AspNetCore.Components.WebAssembly.Hosting
open Microsoft.AspNetCore.Components


type App() =
    inherit ComponentBase()

    let mutable count = 0

    override _.OnInitializedAsync() = task {
        for i in 1..3 do
            // do! Task.Yield()
            // without above line, we we see the issue
            // blazor.webassembly.js:1 
            //  crit: Microsoft.AspNetCore.Components.WebAssembly.Rendering.WebAssemblyRenderer[100]
            //       Unhandled exception rendering component: Cannot wait on monitors on this runtime.
            // System.PlatformNotSupportedException: Cannot wait on monitors on this runtime.
            //    at System.Threading.Monitor.ObjWait(:3043/Int32 millisec…Timeout, Object obj)
            //    at System.Threading.Monitor.Wait(:3043/Object obj, In…millisecondsTimeout)
            //    at System.Threading.ManualResetEventSlim.Wait(:3043/Int32 millisec…n cancellationToken)
            //    at System.Threading.Tasks.Task.SpinThenBlockingWait(:3043/Int32 millisec…n cancellationToken)
            //    at System.Threading.Tasks.Task.InternalWaitCore(:3043/Int32 millisec…n cancellationToken)
            //    at System.Threading.Tasks.Task.InternalWait(:3043/Int32 millisec…n cancellationToken)
            //    at Startup.OnInitializedAsync@14.MoveNext((index))
            
            do! Task.Delay 1000
            count <- count + i
    }

    override _.BuildRenderTree(builder) =
        builder.OpenElement(0, "h1")
        builder.AddContent(1, "Hello, World! count =")
        builder.AddContent(2, count)
        builder.CloseElement()


let builder = WebAssemblyHostBuilder.CreateDefault(Environment.GetCommandLineArgs())

builder.RootComponents.Add<App>("#app")

builder.Build().RunAsync()
