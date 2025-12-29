List<string> products = ["banana", "apple", "kiwi"];
Cache<string>.Add("banana");
Cache<string>.Add("apple");
var get = Cache<string>.Get();
foreach (var item in get)
{
    System.Console.WriteLine(item);
}