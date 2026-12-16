module Catalog

open System
open Domain

// Owner: B.

// Helper so the product list below stays short and readable.
let private product name (price: decimal) description =
    { Name = name; Price = price; Description = description }

// The store's products: name -> Product.
let products : Map<string, Product> =
    [ product "Apple"      5.50m   "Fresh red apple, sold by the piece."
      product "Banana"     3.25m   "Ripe yellow banana."
      product "Bread"      12.00m  "Whole wheat loaf, baked today."
      product "Milk"       28.00m  "1 litre of full-cream milk."
      product "Eggs"       45.00m  "Box of 10 farm eggs."
      product "Cheese"     60.00m  "250 g of white cheese."
      product "Rice"       35.00m  "1 kg bag of white rice."
      product "Coffee"     95.00m  "200 g of ground coffee."
      product "Tea"        30.00m  "Box of 25 black tea bags."
      product "Chocolate"  20.00m  "Milk chocolate bar, 100 g."
      product "Water"      7.00m   "1.5 litre bottle of mineral water."
      product "Grapes"     40.00m  "1 kg of green grapes." ]
    |> List.map (fun p -> p.Name, p)
    |> Map.ofList

// All products, sorted by name (Map keeps its keys in order).
let all () : Product list =
    products |> Map.toList |> List.map snd

// Case-insensitive lookup: "apple", " APPLE " and "Apple" all find Apple.
let tryFind (name: string) : Product option =
    let typed = if isNull name then "" else name.Trim()
    all ()
    |> List.tryFind (fun p -> String.Equals(p.Name, typed, StringComparison.OrdinalIgnoreCase))

// Products whose name contains the text, ignoring case (for the search box).
// Empty text -> every product.
let search (text: string) : Product list =
    let typed = if isNull text then "" else text.Trim()
    all ()
    |> List.filter (fun p -> p.Name.Contains(typed, StringComparison.OrdinalIgnoreCase))
