List<Customer> customers = new()
{
    new Customer{Id=1,Name="ahmad"},
    new Customer{Id=2,Name="sara"},
    new Customer{Id=3,Name="mohammed"},
    new Customer{Id=4,Name="ali"},
    new Customer{Id=5,Name="yasser"},
    new Customer{Id=6,Name="amar"},
};

List <Order> orders = new()
{
    new Order{Id=1,CustomerId=1,Amount=150,Items=new List<string>{"Keyboard","mouse"}},
    new Order{Id=2,CustomerId=1,Amount=300,Items=new List<string>{"monitor"}},
    new Order{Id=3,CustomerId=2,Amount=90,Items=new List<string>{"Headphones","charger"}},
    new Order{Id=4,CustomerId=3,Amount=220,Items=new List<string>{"chair"}},
    new Order{Id=5,CustomerId=4,Amount=400,Items=new List<string>{"laptop","bag"}},
    new Order{Id=6,CustomerId=5,Amount=180,Items=new List<string>{"camera"}},
    new Order{Id=7,CustomerId=5,Amount=30,Items=new List<string>{"food"}},
    new Order{Id=8,CustomerId=2,Amount=45,Items=new List<string>{"cable"}},
};

Console.WriteLine("----------------------------");

var totalsByCustomer = orders.GroupBy(order => order.CustomerId).Select(groub => new
{
    CustomerId=groub.Key,
    TotalAmount=groub.Sum(order=>order.Amount)
});

Console.WriteLine("total amount ber customer : ");
foreach(var total in totalsByCustomer)
{
    Console.WriteLine($"customerId: {total.CustomerId}, total:{total.TotalAmount}");
}
Console.WriteLine("----------------------------");

var customerOrders=customers.Join(
    orders,
    customer=>customer.Id,
    order=>order.CustomerId,
    (customer, order) => new
    {
        CustomerName=customer.Name,
        OrderAmount=order.Amount
    }
    );
    
Console.WriteLine("Customers orders : ");
foreach(var item in customerOrders)
{
    Console.WriteLine($"{item.CustomerName} : {item.OrderAmount}");
}

Console.WriteLine("----------------------------");

var allItems = orders.SelectMany(order=>order.Items);
Console.WriteLine("all order items : ");
foreach(string item in allItems)
{
    Console.WriteLine(item);
}
Console.WriteLine("----------------------------");

var expensiveOrders=orders.Where(order=>order.Amount>200); // deferred query

// here we add a new item to the collection and the query is not executed yet
orders.Add(new Order{Id=9,CustomerId=6,Amount=500,Items=new List<string>{"Iphone","apple"}});

Console.WriteLine("orders with amount more than 200 : ");

// the new order will appears because the query will be executed in foreach , thats the mean that the execution
// will happen after adding the item to the collection
foreach(Order order in expensiveOrders)
{
    Console.WriteLine($"Order id : {order.Id}, amount : {order.Amount}");
}

Console.WriteLine("----------------------------");

// the classes is created with public access modifier to make it easier and the focus is on applying the required LINQ tasks
public class Customer
{
    public int Id{set;get;}
    public string Name{set;get;}=string.Empty;

}
public class Order
{
    public int Id{get;set;}
    public int CustomerId{get;set;}
    public decimal Amount{get;set;}
    public List<string> Items{get;set;}=new();
}