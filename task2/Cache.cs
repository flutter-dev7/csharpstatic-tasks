public static class Cache<T> {
    private static List<T> _products = new();
    public static List<T> Get()
    {
        return _products;
    }
    public static void Add(T product)
    {
        _products.Add(product);
    }
    public static void Remove(T product)
    {
        _products.Remove(product);
    }
}