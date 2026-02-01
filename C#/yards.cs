double meteres = double.Parse(Console.ReadLine());
double pricePerMeter = meteres * 7.61;
double discount = pricePerMeter * 18 / 100;
double result = pricePerMeter - discount;

Console.WriteLine($"The final price is {result}");
Console.WriteLine($"The discount is: {discount}");