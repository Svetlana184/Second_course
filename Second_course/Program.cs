//ПОВТОРЕНИЕ

//1.	Пользователь вводит значение катетов прямоугольного треугольника.
//Вычислить и вывести гипотенузу, площадь и периметр треугольника
try
{
    Console.WriteLine("введите первый катет");
    int a1 = int.Parse(Console.ReadLine());
    Console.WriteLine("введите второй катет");
    int b1 = int.Parse(Console.ReadLine());
    int c1 = a1 * a1 + b1 * b1;
    Console.WriteLine($"гипотенуза: {c1}");
    int perimetr = a1 + b1 + c1;
    Console.WriteLine($"периметр: {perimetr}");
    int area = a1 * b1 / 2;
    Console.WriteLine($"площадь: {area}");
}
catch
{
    Console.WriteLine("ошибка ввода");
}
//2. Пользователь вводит число.
//Проверить, простое ли оно, вывести true, если да, и false, если нет.
//Проверка на простое число с помощью логических операторов

//3. Вводятся три стороны треугольника, проверить, является ли треугольник прямоугольным

//4.	Требуется определить, является ли данный год високосным.
//Напомним, что год является високосным, если:
//-его номер кратен 4, но не кратен 100
//- он кратен 400.



//ОПЕРАЦИИ СРАВНЕНИЯ
int a = 10;
int b = 4;

bool c = a == b;    // false

bool d = a != b;    // true
bool e = a != 10;   // false

bool f = a < b;     // false
bool g = a > b;     // true
bool h = a > 25;    // false

bool i = a <= b;     // false
bool j = a <= 25;    // true
bool k = a >= b;     // true
bool m = a >= 25;    // false


//ЛОГИЧЕСКИЕ ОПЕРАЦИИ
bool x1 = (5 > 6) | (4 < 6); // 5 > 6 - false, 4 < 6 - true, поэтому возвращается true
bool x2 = (5 > 6) | (4 > 6); // 5 > 6 - false, 4 > 6 - false, поэтому возвращается false

bool x3 = (5 > 6) & (4 < 6); // 5 > 6 - false, 4 < 6 - true, поэтому возвращается false
bool x4 = (5 < 6) & (4 < 6); // 5 < 6 - true, 4 < 6 - true, поэтому возвращается true

bool x5 = (5 > 6) || (4 < 6); // 5 > 6 - false, 4 < 6 - true, поэтому возвращается true
bool x6 = (5 > 6) || (4 > 6); // 5 > 6 - false, 4 > 6 - false, поэтому возвращается false

bool x7 = (5 > 6) && (4 < 6); // 5 > 6 - false, 4 < 6 - true, поэтому возвращается false
bool x8 = (5 < 6) && (4 < 6); // 5 < 6 - true, 4 < 6 - true, поэтому возвращается true

bool y = true;
bool x = !y;    // false

bool x9 = (5 > 6) ^ (4 < 6); // 5 > 6 - false, 4 < 6 - true, поэтому возвращается true
bool x10 = (50 > 6) ^ (4 / 2 < 3); // 50 > 6 - true, 4/2 < 3 - true, поэтому возвращается false

//IF

//SWITCH

//ТЕРНАРНЫЙ ОПЕРАТОР
