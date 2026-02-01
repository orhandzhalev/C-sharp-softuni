int lenght = int.Parse(Console.ReadLine());
int width = int.Parse(Console.ReadLine());
int hight = int.Parse(Console.ReadLine());
double precent = double.Parse(Console.ReadLine());

int volume = lenght * width * hight;
double volumeInLeters = volume * 0.001;
double takenPlace = precent / 100;
double letersNeeded = volumeInLeters * (1 - takenPlace);

Console.WriteLine(letersNeeded);