module Cart

open Domain

// Owner: C.
let empty : Cart = []

let add (name: string) (cart: Cart) : Result<Cart, string> = failwith "TODO"

// Make this `let rec` when it becomes the recursive version.
let removeOne (name: string) (cart: Cart) : Cart = failwith "TODO"

let total (cart: Cart) : decimal = failwith "TODO"

// (name, quantity, line total)
let summary (cart: Cart) : (string * int * decimal) list = failwith "TODO"

let receipt (cart: Cart) : string = failwith "TODO"
