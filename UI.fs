module UI

open System.Windows.Forms

// Owner: D builds layout + browse; A builds the cart side.
let createMainForm () : Form =
    new Form(Text = "PL3 Simple Store", Width = 800, Height = 500)
