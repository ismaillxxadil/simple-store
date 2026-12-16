// Run with: dotnet fsi tests.fsx   (not part of the build; works on any OS)
#load "Domain.fs" "Catalog.fs" "Cart.fs"

let check name ok = printfn "%s   %s" (if ok then "PASS" else "FAIL") name

// B adds catalog tests here, C adds cart tests here. Example:
// check "empty total is zero" (Cart.total Cart.empty = 0m)
check "cart starts empty" (Cart.empty = [])

// ---- Catalog (B) ----
check "catalog has at least 8 products" (List.length (Catalog.all ()) >= 8)
check "all () matches the products map" (List.length (Catalog.all ()) = Map.count Catalog.products)
check "every price is positive" (Catalog.all () |> List.forall (fun p -> p.Price > 0m))
check "map keys match product names" (Catalog.products |> Map.forall (fun key p -> key = p.Name))
check "tryFind exact name" (Catalog.tryFind "Apple" |> Option.map (fun p -> p.Price) = Some 5.50m)
check "tryFind ignores case" ((Catalog.tryFind "aPPle").IsSome)
check "tryFind trims spaces" ((Catalog.tryFind "  milk  ").IsSome)
check "tryFind unknown is None" (Catalog.tryFind "Laptop" = None)
check "tryFind empty is None" (Catalog.tryFind "" = None)
check "search partial name" (Catalog.search "ap" |> List.map (fun p -> p.Name) = [ "Apple"; "Grapes" ])
check "search ignores case" (Catalog.search "BREAD" |> List.map (fun p -> p.Name) = [ "Bread" ])
check "search no match is empty" (Catalog.search "xyz" = [])
check "search empty text returns all" (Catalog.search "" = Catalog.all ())

// ---- Cart works with the catalog ----
check "add known product" (Cart.add "apple" Cart.empty = Ok [ "Apple" ])
check "add unknown product fails" (match Cart.add "Laptop" Cart.empty with Error _ -> true | Ok _ -> false)
check "total of two products" (Cart.total [ "Apple"; "Bread" ] = 17.50m)

// ---- Cart (C) ----
// Uses the first two catalog products, so these tests keep passing if B changes the list.
let p1 = (Catalog.all ()).[0]
let p2 = (Catalog.all ()).[1]

// Add names one after another; stop at the first Error (Result.bind).
let build (names: string list) : Result<Domain.Cart, string> =
    names |> List.fold (fun acc n -> acc |> Result.bind (Cart.add n)) (Ok Cart.empty)

let isError r = match r with Error _ -> true | Ok _ -> false

check "add stores the official name (ignores case and spaces)"
    (Cart.add ("  " + p1.Name.ToUpper() + " ") Cart.empty = Ok [ p1.Name ])
check "add an empty name gives Error" (isError (Cart.add "   " Cart.empty))
check "add the same product twice keeps 2 copies" (build [ p1.Name; p1.Name ] = Ok [ p1.Name; p1.Name ])
check "add does not change the old cart (immutability)"
    (let old = [ p2.Name ]
     Cart.add p1.Name old |> ignore
     old = [ p2.Name ])

check "removeOne removes only the first copy"
    (Cart.removeOne p1.Name [ p1.Name; p2.Name; p1.Name ] = [ p2.Name; p1.Name ])
check "removeOne of a missing name leaves the cart the same"
    (Cart.removeOne "NoSuchProduct123" [ p1.Name; p2.Name ] = [ p1.Name; p2.Name ])
check "removeOne on empty cart gives empty cart" (Cart.removeOne p1.Name [] = [])

check "total of empty cart is 0" (Cart.total Cart.empty = 0m)
check "total sums all copies" (Cart.total [ p1.Name; p1.Name; p2.Name ] = p1.Price * 2m + p2.Price)

check "summary groups quantities and line totals"
    (Cart.summary [ p1.Name; p2.Name; p1.Name ] = [ (p1.Name, 2, p1.Price * 2m); (p2.Name, 1, p2.Price) ])
check "summary of empty cart is empty" (Cart.summary [] = [])

check "receipt of empty cart is a friendly message" (Cart.receipt [] = "Your cart is empty.")
check "receipt shows product names and TOTAL"
    (let r = Cart.receipt [ p1.Name; p2.Name ]
     r.Contains p1.Name && r.Contains p2.Name && r.Contains "TOTAL")

check "saveReceipt on empty cart gives Error" (isError (Cart.saveReceipt (System.IO.Path.GetTempPath()) []))
check "saveReceipt writes the receipt to a .txt file"
    (let cart = [ p1.Name; p2.Name ]
     match Cart.saveReceipt (System.IO.Path.GetTempPath()) cart with
     | Ok path ->
         let ok = path.EndsWith ".txt" && System.IO.File.ReadAllText path = Cart.receipt cart
         System.IO.File.Delete path
         ok
     | Error _ -> false)
