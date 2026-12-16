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
