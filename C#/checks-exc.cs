// seconds - 1
int firstTime = int.Parse(Console.ReadLine());
int secondTime = int.Parse(Console.ReadLine());
int thirdTime = int.Parse(Console.ReadLine());
int totalTime = firstTime + secondTime + thirdTime;

int minutes = totalTime / 60;
int seconds = totalTime % 60;

if (seconds < 10)
{
    Console.WriteLine($"{minutes}:0{seconds}");
}
else
{
    Console.WriteLine($"{minutes}:{seconds}");
}

// bonus points - 2

int number = int.Parse(Console.ReadLine());
double bonus = 0.0;
if (number <= 100)
{
    bonus = 5;
}
else if (number > 1000)
{
     bonus = number * 0.1;
}
else if (number > 100)
{
    bonus = number * 0.2;
}


if (number % 2 == 0)
{
    bonus += 1;
}
else if (number % 10 == 5)
{
    bonus += 2;
}
Console.WriteLine(bonus);
Console.WriteLine(number + bonus);

// time + 15 minutes

int inputHours = int.Parse(Console.ReadLine());
int inputMinutes = int.Parse(Console.ReadLine());

int minutesPlus15 = inputMinutes + 15;

int hours = inputHours + minutesPlus15 / 60;
int minutes = minutesPlus15 % 60;

if (hours == 24){
    hours = 0;
}

if (minutes < 10){
    Console.WriteLine($"{hours}:0{minutes}");
} else {
    Console.WriteLine($"{hours}:{minutes}");
}
  


// toy shop - 4

double tripPrice = double.Parse(Console.ReadLine());
int puzzles = int.Parse(Console.ReadLine());
int talkingDolls = int.Parse(Console.ReadLine());
int teddyBears = int.Parse(Console.ReadLine());
int minnions = int.Parse(Console.ReadLine());
int trucks = int.Parse(Console.ReadLine());

double puzzlePrice = puzzles * 2.60;
double talkingDollPrice = talkingDolls * 3.00;
double teddyBearPrice = teddyBears * 4.10;
double minnionsPrice = minnions * 8.20;
double truckPrice = trucks *2.00;

double income = puzzlePrice + talkingDollPrice + teddyBearPrice + minnionsPrice + truckPrice;
int countOfToys = puzzles + talkingDolls + teddyBears + minnions + trucks;

if (countOfToys >= 50 ){
    income = income - (income * 25 / 100);
}

double rent = income * 0.1;
double finalIncome = income - rent;

if (finalIncome >= tripPrice)
{
    double remainingMoney = finalIncome - tripPrice;
    Console.WriteLine($"Yes! {remainingMoney:F2} lv left.");
}
else
{
    double neededMoney = tripPrice - finalIncome;
    Console.WriteLine($"Not enough money! {neededMoney:F2} lv needed.");
}

// movies - 5


double budget = double.Parse(Console.ReadLine());
int statists = int.Parse(Console.ReadLine());
double outfit = double.Parse(Console.ReadLine());

double decor = budget * 0.1;
double clothingCost = statists * outfit;

if (statists > 150){
    clothingCost -= clothingCost * 0.1;
}
double totalCost = decor + clothingCost;
if (totalCost > budget){ 
    
    Console.WriteLine("Not enough money!");
    Console.WriteLine($"Wingard needs {totalCost - budget:F2} leva more.");
} else
{
    Console.WriteLine("Action!");
    Console.WriteLine($"Wingard starts filming with {budget - totalCost:F2} leva left.");
}

// world record - 6

double recordInSeconds = double.Parse(Console.ReadLine());
double distanceInMeteres = double.Parse(Console.ReadLine());
double timeInSecondsPerMeter = double.Parse(Console.ReadLine());

double timeForSwim = distanceInMeteres * timeInSecondsPerMeter;
double timeDelay = Math.Floor(distanceInMeteres / 15);
double finalTimeForSwimming = timeForSwim + (timeDelay * 12.5);

if (finalTimeForSwimming < recordInSeconds){
    Console.WriteLine($" Yes, he succeeded! The new world record is {finalTimeForSwimming:F2} seconds.");
} else {
    double neededTime = finalTimeForSwimming - recordInSeconds;
    Console.WriteLine($"No, he failed! He was {neededTime:F2} seconds slower.");
}

// shopping - 7

double petersBudget = double.Parse(Console.ReadLine());
int videoCards = int.Parse(Console.ReadLine());
int procesors = int.Parse(Console.ReadLine());
int RAM = int.Parse(Console.ReadLine());

double videoCardPrice = 250 * videoCards;
double procesorPrice = 0.35 * videoCardPrice * procesors;
double RAMPrice = 0.1 * videoCardPrice * RAM;
double totalPrice = videoCardPrice + procesorPrice + RAMPrice;

if (videoCards > procesors) {
    totalPrice *= 0.85;
}

if (petersBudget >= totalPrice) {
    double reminingBudget = petersBudget - totalPrice;
    Console.WriteLine($"You have {reminingBudget:F2} leva left!");
} else {
    double neededMoney = totalPrice - petersBudget;
    Console.WriteLine($"Not enough money! You need {neededMoney:F2} leva more!");
}


// lunch break - 8

string seriesMovie = Console.ReadLine();
int episodeTime = int.Parse(Console.ReadLine());
int breakTime = int.Parse(Console.ReadLine());

double timeForLunch = breakTime / 8.0;
double restTime = breakTime / 4.0;

double totalTime = episodeTime + timeForLunch + restTime;

double difference = Math.Abs(totalTime - breakTime);
if (totalTime <= breakTime){

    Console.WriteLine($"You have enough time to watch {seriesMovie} and left with {Math.Ceiling(difference)} minutes free time.");
} else {
    Console.WriteLine($"You don't have enough time to watch {seriesMovie}, you need {Math.Ceiling(difference)} more minutes.");
}