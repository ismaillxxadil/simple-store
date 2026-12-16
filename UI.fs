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

    let layout columns rows =
        new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = columns, RowCount = rows)

    let fill = DockStyle.Fill
    let heading text =
        new Label(Text = text, Dock = fill, AutoSize = true, Margin = Padding(3, 6, 3, 10),
                  Font = new System.Drawing.Font(form.Font.FontFamily, 14.0f, System.Drawing.FontStyle.Bold))

    let button text =
        new Button(Text = text, Dock = fill, AutoSize = true, Padding = Padding(5),
                   UseVisualStyleBackColor = true)

    let listBox () =
        new ListBox(Dock = fill, IntegralHeight = false, HorizontalScrollbar = true)

    let main = layout 2 1
    main.Padding <- Padding(14)
    main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55.0f)) |> ignore
    main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45.0f)) |> ignore
    form.Controls.Add(main)

    // Only the list grows vertically, keeping the actions at the bottom.
    let panel column title listRow =
        let section = layout 1 (listRow + 3)
        section.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0f)) |> ignore
        for row in 0 .. listRow + 2 do
            let style =
                if row = listRow then new RowStyle(SizeType.Percent, 100.0f)
                else new RowStyle(SizeType.AutoSize)
            section.RowStyles.Add(style) |> ignore
        section.Controls.Add(heading title, 0, 0)
        main.Controls.Add(section, column, 0)
        section

    let browse = panel 0 "Products" 2
    let search = new TextBox(PlaceholderText = "Search products", AccessibleName = "Search products", Dock = fill)
    let products = listBox ()
    let details = new Label(Dock = fill, Height = 64, AutoEllipsis = true)
    let add = button "Add to cart"
    add.Enabled <- false
    browse.Controls.Add(search, 0, 1)
    browse.Controls.Add(products, 0, 2)
    browse.Controls.Add(details, 0, 3)
    browse.Controls.Add(add, 0, 4)

    let basket = panel 1 "Your cart" 1
    let cartList = listBox ()
    let total = heading "Total: 0"
    let actions = layout 2 1
    actions.AutoSize <- true
    actions.Height <- 1
    actions.Margin <- Padding.Empty
    for _ in 1 .. 2 do
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.0f)) |> ignore
    let remove = button "Remove one"
    let checkout = button "Checkout"
    actions.Controls.Add(remove, 0, 0)
    actions.Controls.Add(checkout, 1, 0)
    basket.Controls.Add(cartList, 0, 1)
    basket.Controls.Add(total, 0, 2)
    basket.Controls.Add(actions, 0, 3)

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
            let query = search.Text.Trim()
            products.Items.Clear()
            visible <-
                (if query = "" then Catalog.all () else Catalog.search query)
                |> List.toArray
            for product in visible do
                products.Items.Add(sprintf "%s  —  %s" product.Name (product.Price.ToString("F2"))) |> ignore
            if visible.Length = 0 then
                details.Text <- "No matching products."
                add.Enabled <- false
            else
                products.SelectedIndex <- 0

        search.TextChanged.Add(fun _ -> refreshProducts ())
        add.Click.Add(fun _ ->
            let index = products.SelectedIndex
            if index >= 0 then
                match Cart.add visible.[index].Name cart.Value with
                | Ok updated ->
                    cart.Value <- updated
                    refreshCart ()
                | Error message -> MessageBox.Show(form, message, "Add to cart") |> ignore)
        refreshProducts ()

    form
