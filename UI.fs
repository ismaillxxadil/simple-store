module UI

open System.Windows.Forms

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
            let receipt = Cart.receipt cart.Value
            let folder = System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments)
            let completed =
                match Cart.saveReceipt folder cart.Value with
                | Ok path ->
                    MessageBox.Show(sprintf "%s\n\nSaved to %s" receipt path, "Receipt") |> ignore
                    true
                | Error message ->
                    let prompt = sprintf "%s\n\n%s\nFinish checkout without saving?" receipt message
                    MessageBox.Show(prompt, "Receipt not saved", MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.Yes
            if completed then
                cart.Value <- Cart.empty
                refreshCart ())

    refreshCart ()
    refreshCart

let createMainForm () : Form =
    let form =
        new Form(Text = "PL3 Simple Store", Width = 900, Height = 560,
                 MinimumSize = System.Drawing.Size(720, 460), StartPosition = FormStartPosition.CenterScreen,
                 Font = new System.Drawing.Font("Segoe UI", 10.0f), BackColor = System.Drawing.Color.White)

    let fill = DockStyle.Fill
    let layout widths rows =
        let grid = new TableLayoutPanel(Dock = fill, ColumnCount = List.length widths, RowCount = rows)
        for width in widths do
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width)) |> ignore
        grid

    let heading text =
        new Label(Text = text, Dock = fill, AutoSize = true, Margin = Padding(3, 6, 3, 10),
                  Font = new System.Drawing.Font(form.Font.FontFamily, 14.0f, System.Drawing.FontStyle.Bold))

    let button text =
        new Button(Text = text, Dock = fill, AutoSize = true, Padding = Padding(5),
                   UseVisualStyleBackColor = true)

    let listBox () =
        new ListBox(Dock = fill, IntegralHeight = false, HorizontalScrollbar = true)

    let main = layout [55.0f; 45.0f] 1
    main.Padding <- Padding(14)
    form.Controls.Add(main)

    // Only the list grows vertically, keeping the actions at the bottom.
    let panel column title listRow (controls: Control list) =
        let section = layout [100.0f] (controls.Length + 1)
        (heading title :> Control) :: controls
        |> List.iteri (fun row control ->
            let style =
                if row = listRow then new RowStyle(SizeType.Percent, 100.0f)
                else new RowStyle(SizeType.AutoSize)
            section.RowStyles.Add(style) |> ignore
            section.Controls.Add(control, 0, row))
        main.Controls.Add(section, column, 0)

    let search = new TextBox(PlaceholderText = "Search or press Enter on a full name to add", AccessibleName = "Search products", Dock = fill)
    let products = listBox ()
    let details = new Label(Dock = fill, Height = 64, AutoEllipsis = true)
    let add = button "Add to cart"
    add.Enabled <- false
    panel 0 "Products" 2 [search; products; details; add]

    let cartList = listBox ()
    let total = heading "Total: 0"
    let actions = layout [50.0f; 50.0f] 1
    actions.AutoSize <- true
    actions.Height <- 1
    actions.Margin <- Padding.Empty
    let remove = button "Remove one"
    let checkout = button "Checkout"
    actions.Controls.Add(remove, 0, 0)
    actions.Controls.Add(checkout, 1, 0)
    panel 1 "Your cart" 1 [cartList; total; actions]

    // Disable shopping if the catalog is empty.
    if Map.isEmpty Catalog.products then
        details.Text <- "No products available."
        for control in [ search :> Control; remove; checkout ] do
            control.Enabled <- false
    else
        let cart = ref Cart.empty
        let refreshCart = wireCart cart cartList total remove checkout
        let mutable visible : Domain.Product array = [||]

        products.SelectedIndexChanged.Add(fun _ ->
            let index = products.SelectedIndex
            add.Enabled <- index >= 0
            details.Text <- if index < 0 then "" else visible.[index].Description)

        let refreshProducts () =
            products.Items.Clear()
            visible <- Catalog.search search.Text |> List.toArray
            for product in visible do
                products.Items.Add(sprintf "%s  —  %s" product.Name (product.Price.ToString("F2"))) |> ignore
            add.Enabled <- visible.Length > 0
            if add.Enabled then products.SelectedIndex <- 0
            else details.Text <- "No matching products."

        search.TextChanged.Add(fun _ -> refreshProducts ())
        let addByName name =
            match Cart.add name cart.Value with
            | Ok updated ->
                cart.Value <- updated
                refreshCart ()
                details.Text <- sprintf "Added %s to your cart." (List.last updated)
                if search.Focused then search.SelectAll()
            | Error message -> details.Text <- message
        add.Click.Add(fun _ ->
            if products.SelectedIndex >= 0 then addByName visible.[products.SelectedIndex].Name)
        search.KeyDown.Add(fun key ->
            if key.KeyCode = Keys.Enter then
                key.SuppressKeyPress <- true
                addByName search.Text)
        refreshProducts ()

    form
