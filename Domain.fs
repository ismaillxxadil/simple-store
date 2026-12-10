module Domain

type Product =
    { Name: string
      Price: decimal
      Description: string }

// The spec says: "The cart will be represented as a list of product names."
type Cart = string list
