int yearlyTax = int.Parse(Console.ReadLine());

double shoes = yearlyTax - yearlyTax * 0.4;
double outlet = shoes - shoes * 0.2;
double ball = outlet / 4;
double accessoaries = ball / 5;

double sum = yearlyTax + shoes + outlet + ball + accessoaries;
Console.WriteLine(sum);