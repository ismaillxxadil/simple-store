// Run with: dotnet fsi tests.fsx   (not part of the build; works on any OS)
#load "Domain.fs" "Catalog.fs" "Cart.fs"

let check name ok = printfn "%s   %s" (if ok then "PASS" else "FAIL") name

// B adds catalog tests here, C adds cart tests here. Example:
// check "empty total is zero" (Cart.total Cart.empty = 0m)
check "cart starts empty" (Cart.empty = [])
