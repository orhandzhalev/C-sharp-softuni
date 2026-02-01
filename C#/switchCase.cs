// days of the week - 1-st exc
int day = int.Parse(Console.ReadLine());

switch (day){
    case 1:
    Console.WriteLine("Monday"); break;
    case 2:
    Console.WriteLine("Tuesday"); break;
    case 3:
    Console.WriteLine("Wednesday"); break;
    case 4:
    Console.WriteLine("Thursday"); break;
    case 5:
    Console.WriteLine("Friday"); break;
    case 6:
    Console.WriteLine("Saturday"); break;
    case 7:
    Console.WriteLine("Sunday"); break;

    default:
    Console.WriteLine("Error"); break;
}

// working day and free day - 2-nd exc

string day = Console.ReadLine();

switch (day) 
{
    case "Monday":
    case "Tuesday":
    case "Wednesday":
    case "Thursday":
    case "Friday":
     Console.WriteLine("Working day");
    break;

    case "Satrurday":
    case: "Sunday":
    Console.WriteLine("Weekend");
    break;
    
    default:
    Console.WriteLine("Error");
    break;

}

// animal type - 3-rd exc

string animal = Console.ReadLine();

switch (animal){
    case "dog":
       Console.WriteLine("mammal");
       break;

    case "crocodile":
    case "tortoise":
    case "snake":
        Console.WriteLine("reptile");
        break;

        default:
        Console.WriteLine("unknown");
        break;
}

// Personal Titles - 4-rd exc

double age = double.Parse(Console.ReadLine());
char gender = char.Parse(Console.ReadLine());

if (age >= 16)
{
if (gender == 'm')
{
    Console.WriteLine("Mr.");

} else if (gender == 'f') {
Console.WriteLine("Ms.");
}
} else 
{

if (gender == 'm')
{
    Console.WriteLine("Master");

} else if (gender == 'f') {
Console.WriteLine("Miss");
}
}

// Small shop - 5

string product = Console.ReadLine();
string city = Console.ReadLine();
double quantity = double.Parse(Console.ReadLine());

double priceOfProduct = 0;

if (city == "Sofia"){

switch (product) {
    case "coffee": priceOfProduct = 0.50; break;
    case "water": priceOfProduct = 0.80; break;
    case "beer": priceOfProduct = 1.20; break;
    case "sweets": priceOfProduct = 1.45; break;
    case "peanuts": priceOfProduct = 1.60; break;
}

} else if (city == "Plovdiv"){

switch (product) {
    case "coffee": priceOfProduct = 0.40; break;
    case "water": priceOfProduct = 0.70; break;
    case "beer": priceOfProduct = 1.15; break;
    case "sweets": priceOfProduct = 1.30; break;
    case "peanuts": priceOfProduct = 1.50; break;
}

} else if (city == "Varna"){

switch (product) {
    case "coffee": priceOfProduct = 0.45; break;
    case "water": priceOfProduct = 0.70; break;
    case "beer": priceOfProduct = 1.10; break;
    case "sweets": priceOfProduct = 1.35; break;
    case "peanuts": priceOfProduct = 1.55; break;
}

}

 double finalPrice = quantity * priceOfProduct;
 Console.WriteLine(finalPrice);

 // Number in rage - 6

 int number = int.Parse(Console.ReadLine());

 if (number >= -100 && number <= 100 && number != 0){
    Console.WriteLine("Yes");
 } else {
    Console.WriteLine("No");
 }

 // working hours - 7

 int hours = int.Parse(Console.ReadLine());
 string dayOfTheWeek = Console.ReadLine();

 double officeWorkingHours = double.Parse(Console.ReadLine());

 if (officeWorkingHours < 10 && officeWorkingHours < 18){

if (dayOfTheWeek == "Monday" && dayOfTheWeek == "Tuesday" && dayOfTheWeek == "Wednesday" && dayOfTheWeek == "Thursday" && dayOfTheWeek == "Friday" && dayOfTheWeek == "Saturday") {

   Console.WriteLine("open");
}

 } else {
   Console.WriteLine("closed");
 }

 

 // cinema ticket

 string dayOfTheWeek = Console.ReadLine();

 if (dayOfTheWeek == "Monday" || dayOfTheWeek == "Tuesday" || dayOfTheWeek == "Friday") {
    Console.WriteLine(12);
 } else if (dayOfTheWeek == "Wednesday" || dayOfTheWeek == "Thursday") {
    Console.WriteLine(14);
 } else if (dayOfTheWeek == "Saturday" || dayOfTheWeek == "Sunday") {
    Console.WriteLine(16);
 }

 // fruit or vegetable - 9

 string nameOfProduct = Console.ReadLine();

 if (nameOfProduct == "banana" || nameOfProduct == "apple" || nameOfProduct == "kiwi" || nameOfProduct == "cherry" || nameOfProduct == "lemon" || nameOfProduct == "grapes") {
    Console.WriteLine("fruit");
 } else if (nameOfProduct == "tomato" || nameOfProduct == "cucumber" || nameOfProduct == "pepper" || nameOfProduct == "carrot") {
    Console.WriteLine("vegetable");
 } else {
    Console.WriteLine("unknown");
 }

 // invalid number - 10

 int num = int.Parse(Console.ReadLine());

 bool isValid = num >= 100 && num <= 200 || num == 0;

 if (!isValid) {
   Console.WriteLine("invalid");
 }

 // fruit shop - 11

string fruit = Console.ReadLine();
string dayOfTheWeek = Console.ReadLine();
double quantity = double.Parse(Console.ReadLine());

double finalPrice = 0;

switch (dayOfTheWeek) {
   case "Monday":
   case "Tuesday":
   case "Wednesday":
   case "Thursday":
   case "Friday":
   
   if (fruit == "banana") {
     finalPrice = quantity * 2.50;
   } else if (fruit == "apple") {
      finalPrice = quantity * 1.20;
   } else if (fruit == "orange") {
      finalPrice = quantity * 0.85;
   } else if (fruit == "grapefruit") {
      finalPrice = quantity * 1.45;
   } else if (fruit == "kiwi") {
      finalPrice = quantity * 2.70;
   } else if (fruit == "pineapple") {
      finalPrice = quantity * 5.50;
   } else if (fruit == "grapes") {
      finalPrice = quantity * 3.85;
   } else {
      Console.WriteLine("error");
   }

   break;

   case "Satrurday":
   case: "Sunday":

   if (fruit == "banana") {
     finalPrice = quantity * 2.70;
   } else if (fruit == "apple") {
      finalPrice = quantity * 1.25;
   } else if (fruit == "orange") {
      finalPrice = quantity * 0.90;
   } else if (fruit == "grapefruit") {
      finalPrice = quantity * 1.60;
   } else if (fruit == "kiwi") {
      finalPrice = quantity * 3.00;
   } else if (fruit == "pineapple") {
      finalPrice = quantity * 5.60;
   } else if (fruit == "grapes") {
      finalPrice = quantity * 4.20;
   } else {
      Console.WriteLine("error");
   }
   break;

   default:
   Console.WriteLine("error");
   break;
}
if (finalPrice > 0) {
   Console.WriteLine($"{finalPrice:F2}");
}


