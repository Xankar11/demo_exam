public static void AddProduct(Product product)
{
    products.Add(product);
}

public static IEnumerable<Product> GetAllProducts()
{
    return products;
}

public static bool UpdateProduct(int id, Product updatedProduct)
{
    var existingProduct = products.Find(p => p.Id == id);
    if (existingProduct != null)
    {
        existingProduct.Name = updatedProduct.Name;
        existingProduct.Price = updatedProduct.Price;
        return true;
    }
    return false;
}
