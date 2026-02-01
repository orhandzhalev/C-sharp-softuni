int firstNumber = int.Parse(Console.ReadLine());
int secondNumber = int.Parse(Console.ReadLine());

if (firstNumber > secondNumber) {
    Console.WriteLine(firstNumber);
} else {
    Console.WriteLine(secondNumber);
}

// even and odd numbers - 3

int num = int.Parse(Console.ReadLine());

if (num % 2 == 0){
    Console.WriteLine("even");
} else {
    Console.WriteLine("odd");
}

// guess the password - 4


string password = Console.ReadLine();

if (string == "s3cr3t!P@ssw0rd"){
    Console.WriteLine("Welcome");
} else {
    Console.WriteLine("Wrong password!");
}

// numbers from 100 to 200 - 5

int wholeNumber = int.Parse(Console.ReadLine());

if (wholeNumber < 100){
    Console.WriteLine("Less than 100");
} else if (wholeNumber >= 100 && wholeNumber <= 200 ){
     Console.WriteLine("Between 100 and 200");
} else {
    Console.WriteLine("Greater than 200");
}

// speed information - 6

double speed = double.Parse (Console.ReadLine());

if (speed <= 10){
    Console.WriteLine("slow");
} else if (speed >= 10 && speed <= 50){
    Console.WriteLine("average");
} else if (speed >= 50 && speed <= 150){
    Console.WriteLine("fast");
} else if (speed >= 100 && speed <= 1000){
    Console.WriteLine("ultra fast");
} else {
    Console.WriteLine("extremely fast");
}

// area of figures - 7

string shape = Console.ReadLine();
double area = 0;

if (shape == "square"){
    double side = double.Parse(Console.ReadLine());
    area = side * side;
    Console.WriteLine($"{area:F3}");
} else if (shape == "rectangle") {
    double sideA = double.Parse(Console.ReadLine());
    double sideB = double.Parse(Console.ReadLine());
    area = sideA * sideB;
    Console.WriteLine($"{area:F3}");
} else if (shape == "circle"){
    double radius = double.Parse(Console.ReadLine());
    area = Math.PI * Math.Pow(radius, 2);
    Console.WriteLine($"{area:F3}");
} else if (shape == "triangle"){
    double sideLenght = double.Parse(Console.ReadLine());
    double hightLenght = double.Parse(Console.ReadLine());
    area = (sideLenght * hightLenght) / 2;
    Console.WriteLine($"{area:F3}");
}


