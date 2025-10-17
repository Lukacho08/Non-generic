using System.Collections;

Console.WriteLine("=== ArrayList – Store Product List ===");
ArrayList products = new ArrayList();
products.Add("Bread");
products.Add("Milk");
products.Add("Coffee");

foreach (var item in products)
    Console.WriteLine("- " + item);

Console.WriteLine("=== Stack – Returned Items Stack ===");
Stack returnedItems = new Stack();
returnedItems.Push("Cooking Oil");
returnedItems.Push("Chocolate");
returnedItems.Push("Butter");

Console.WriteLine("Last returned item: " + returnedItems.Peek());
Console.WriteLine("Removed: " + returnedItems.Pop());
Console.WriteLine("Items left in stack: " + returnedItems.Count);

Console.WriteLine("=== Queue – Customer Queue ===");
Queue customers = new Queue();
customers.Enqueue("Nick");
customers.Enqueue("Anna");
customers.Enqueue("Luke");

Console.WriteLine("First in line: " + customers.Peek());
Console.WriteLine(customers.Dequeue() + " has been served.");
Console.WriteLine("Customers left in queue: " + customers.Count);

Console.WriteLine("=== Hashtable – Customer Points ===");
Hashtable scores = new Hashtable();
scores["Nick"] = 120;
scores["Anna"] = 250;
scores["Luke"] = 180;

Console.WriteLine("Anna's points: " + scores["Anna"]);

Console.WriteLine("=== SortedList – Product Prices (Sorted by Name) ===");
SortedList priceList = new SortedList();
priceList["Banana"] = 3.5;
priceList["Apple"] = 2.2;
priceList["Pineapple"] = 5.0;

foreach (DictionaryEntry item in priceList)
    Console.WriteLine($"{item.Key}: {item.Value} USD");

Console.WriteLine("\nProgram finished successfully.");
      