int nylon = int.Parse(Console.ReadLine());
int paint = int.Parse(Console.WriteLine());
int diluent = int.Parse(Console.ReadLine());
int hours = int.Parse(Console.ReadLine());

double nylonCosts = (nylon + 2) * 1.5;
double paintCosts = 1.1 * paint * 14.5;
double diluentCosts = diluent * 5;
double materialCosts = nylonCosts + paintCosts + diluentCosts + 0.4;

double wagePerHour = 0.3 * materialCosts;
double result = wagePerHour + materialCosts * hours;

Console.WriteLine(result);
