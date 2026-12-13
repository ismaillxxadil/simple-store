module Cart

open Domain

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

let receipt (cart: Cart) : string = failwith "TODO"