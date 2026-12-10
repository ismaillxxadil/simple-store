module Catalog

open Domain

// Owner: B. Fill with at least 8 products (name -> Product).
let products : Map<string, Product> = Map.empty

let all () : Product list = failwith "TODO"

// Case-insensitive lookup.
let tryFind (name: string) : Product option = failwith "TODO"

// Products whose name contains the text (for the search box).
let search (text: string) : Product list = failwith "TODO"
