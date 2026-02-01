int pens = int.Parse(Console.ReadLine());
int markers = int.Parse(Console.ReadLine());
int liters = int.Parse(Console.ReadLine());
int discount = int.Parse(Console.ReadLine());

double total = (pens * 5.80) + (markers * 7.20) + (liters * 1.20);
double discountDecimal = discount / 100;
double finalResult = total - (total * discountDecimal);
Console.WriteLine(finalResult);