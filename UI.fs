module UI

open System.Windows.Forms

// Owner: D builds layout + browse; A builds the cart side.

// Cart side (A). D creates the controls and passes them in.
// Returns refreshCart so the Add button can redraw the cart too.
let wireCart
    (cart: Domain.Cart ref)
    (cartList: ListBox)
    (totalLabel: Label)
    (removeButton: Button)
    (checkoutButton: Button)
    : unit -> unit =

    let refreshCart () =
        cartList.Items.Clear()
        for (name, quantity, lineTotal) in Cart.summary cart.Value do
            cartList.Items.Add(sprintf "%s x%d = %M" name quantity lineTotal) |> ignore
        totalLabel.Text <- sprintf "Total: %M" (Cart.total cart.Value)

    removeButton.Click.Add(fun _ ->
        let index = cartList.SelectedIndex
        if index < 0 then
            MessageBox.Show("Select an item to remove first.") |> ignore
        else
            // Row number in the ListBox = position in the summary
            let name, _, _ = (Cart.summary cart.Value).[index]
            cart.Value <- Cart.removeOne name cart.Value
            refreshCart ())

    checkoutButton.Click.Add(fun _ ->
        if List.isEmpty cart.Value then
            MessageBox.Show("Your cart is empty.") |> ignore
        else
            MessageBox.Show(Cart.receipt cart.Value, "Receipt") |> ignore
            cart.Value <- Cart.empty
            refreshCart ())

    refreshCart ()
    refreshCart

let createMainForm () : Form =
    new Form(Text = "PL3 Simple Store", Width = 800, Height = 500)
