//Въвеждаме входни данни
int chickenMenu = int.Parse(Console.ReadLine());
int fishMenu = int.Parse(Console.ReadLine());
int veggieMenu = int.Parse(Console.ReadLine());

//Въвеждаме цени на менютата
double chickenMenuPrice = 10.50;
double fishMenuPrice = 12.40;
double veggieMenuPrice = 8.15;

//Обща храна на менюта
double total = (chickenMenu * chickenMenuPrice) + (fishMenu * fishMenuPrice) + (veggieMenu * veggieMenuPrice);
//добавяне на 20% към обшата сума за десерт

double dessert = total * 0.2;

//добавяне на 2.50 лв за доставка
double delivery = 2.50;

double finalPrice = total + dessert + delivery;

Console.WriteLine(finalPrice);