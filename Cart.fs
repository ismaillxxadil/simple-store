module Cart

open Domain
open System
open System.IO

// Owner: C.
let empty : Cart = []

// Add one product by name.
// Ok newCart  -> product exists, its official name is added at the end
// Error msg   -> empty name or unknown product (the GUI shows msg)
let add (name: string) (cart: Cart) : Result<Cart, string> =
    let typed = if isNull name then "" else name.Trim()
    match typed with
    | "" -> Error "Please type a product name."
    | n ->
        match Catalog.tryFind n with
        | Some product -> Ok (cart @ [ product.Name ])
        | None -> Error (sprintf "Product \"%s\" is not in the store." n)

// Remove ONE copy of a product (the first one found), recursively.
//   []         -> nothing to remove
//   x :: rest  -> if x is the name, drop it and stop; otherwise keep x and search rest
let rec removeOne (name: string) (cart: Cart) : Cart =
    match cart with
    | [] -> []
    | x :: rest when System.String.Equals(x, name, System.StringComparison.OrdinalIgnoreCase) -> rest
    | x :: rest -> x :: removeOne name rest

// Total price: keep names found in the catalog, then add their prices.
let total (cart: Cart) : decimal =
    cart
    |> List.choose Catalog.tryFind
    |> List.sumBy (fun p -> p.Price)

// (name, quantity, line total)
let summary (cart: Cart) : (string * int * decimal) list =
    cart
    |> List.countBy id
    |> List.choose (fun (name, qty) ->
        match Catalog.tryFind name with
        | Some p -> Some (p.Name, qty, p.Price * decimal qty)
        | None -> None)

// Money as text with 2 decimals, e.g. 150 -> "150.00"
let private money (d: decimal) = d.ToString("0.00")

// The receipt as plain text (shown at Checkout and saved to the .txt file).
let receipt (cart: Cart) : string =
    match cart with
    | [] -> "Your cart is empty."
    | _ ->
        let lines =
            summary cart
            |> List.map (fun (name, qty, lineTotal) ->
                sprintf "%-20s x%-3d %10s" name qty (money lineTotal))
        let header = [ "======= PL3 Simple Store ======="; "" ]
        let footer =
            [ "--------------------------------------"
              sprintf "%-25s %10s" "TOTAL" (money (total cart))
              sprintf "Items: %d" (List.length cart) ]
        (header @ lines @ footer) |> String.concat System.Environment.NewLine

// Extra: save the receipt to a .txt file with System.IO.
// Returns Ok fullPath, or Error message (empty cart, or the disk write failed).
let saveReceipt (folder: string) (cart: Cart) : Result<string, string> =
    match cart with
    | [] -> Error "The cart is empty, there is no receipt to save."
    | _ when String.IsNullOrWhiteSpace folder -> Error "No receipt folder is available."
    | _ ->
        try
            let stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss")
            let fileName = sprintf "receipt_%s_%s.txt" stamp (Guid.NewGuid().ToString("N"))
            let path = Path.Combine(folder, fileName)
            File.WriteAllText(path, receipt cart)
            Ok path
        with ex ->
            Error (sprintf "Could not save the receipt: %s" ex.Message)
