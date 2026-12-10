module Program

open System
open System.Windows.Forms

[<STAThread>]          // Windows Forms needs a single-threaded apartment
[<EntryPoint>]         // marks main; must be in the LAST file of the project
let main _ =
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(false)
    Application.Run(UI.createMainForm ())
    0
