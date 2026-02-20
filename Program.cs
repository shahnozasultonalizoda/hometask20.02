// See https://aka.ms/new-console-template for more information

                                //ClassTask
// //1
// var fruits = new List<string>();
// //2
// fruits.AddRange(new[] { "apple", "banana", "orange" });
// //3
// System.Console.WriteLine(fruits.Count);

// //4
// foreach (var fruit in fruits)
// {

//     Console.WriteLine(fruit);
// }
// //5
// fruits.Remove("banana");
// //6
// foreach (var fruit in fruits)
// {
//     if (fruit == "apple")
//     {
//         Console.WriteLine(true);
//     }
// }
// //or
// Console.WriteLine(fruits.Contains("apple"));
// //7

// var newFruits = new List<string>(fruits);
// //8
// fruits.Clear();
// //9
// fruits.Insert(0, "grape");
// //10
// Console.WriteLine(fruits[1]);
// fruits.RemoveAt(1);
// //11
// Console.WriteLine(fruits.Count == 0);
// //12
// fruits.Sort();
// foreach (var item in fruits)
// {
//     System.Console.Write(item + " ");
// }



// //13
// fruits.Reverse();
// foreach (var item in fruits)
// {
//     System.Console.Write(item + " ");
// }
// System.Console.WriteLine(" ");
// //14
// var newfruits = new List<string>() { "Lemon", "Apricot", "Watermelon" , "Lime" };
// fruits.AddRange(newfruits);
// foreach (var item in fruits)
// {
//     System.Console.WriteLine(item);
// }
// //15
// // fruits.IndexOf("apple");
// Console.WriteLine(fruits.IndexOf("Watermelon"));
// //16
// fruits.RemoveAll(fruit => fruit.Length > 5);
// foreach (var item in fruits)
// {
//     System.Console.WriteLine(item);
// }
// //17
// System.Console.WriteLine(fruits.Count(fruit => fruit.StartsWith("L") ));
// //18
// fruits.Reverse();
// foreach(var item in fruits)
// {
//     System.Console.Write(item+" ");
// }
// System.Console.WriteLine(" ");
// //19
// foreach(var item in fruits)
// {
//     System.Console.Write(item+", ");
// }


                                //HomeTask

//task1
// List<int> numbers = new List<int>{ 1, 2, 3, 4, 5 };
// int sum=0;
// foreach(int n in numbers)
// {
//     sum+=n;
// }

//Console.WriteLine("The sum of all the elements in the list is: " + sum);

//task2
// List<string> words = new List<string>{ "hello", "world", "!" };
// string concat = string.Join(" " ,words);

// Console.WriteLine("The concatenated string is: " + concat);

//task3
// List<DateTime> dates =new List<DateTime>
// {
//     new DateTime(2020 ,10, 1),
//     new DateTime(2022 ,8, 15),
//     new DateTime(2021, 4, 28)
// };

// dates.Sort();

// Console.WriteLine("The sorted dates are:");
// foreach(DateTime date in dates)
// {
//  Console.WriteLine(date.ToShortDateString());
// }

//task4
// List<double> numbers = new List<double>{ 3.5, 2.7, 6.9, 1.2 };
// // double c =numbers.Count();
// double sum =0;
// foreach(double n in numbers)
// {
//     sum += n;
// }

// double average= sum/numbers.Count;

// Console.WriteLine("The average value of all the elements in the list is: " + average);

//Task5
// List<int> numbers = new List<int>{ 1, 2, 3, 4, 5 };
// Console.WriteLine("The filtered numbers are:");

// List<int> evenNumbers = numbers.FindAll(n => n%2==0);

// foreach(int number in evenNumbers)
// {
//  Console.Write(number+" ");
// }

//task6
// List<bool> values = new List<bool>{ true, true, true };
// bool allTrue = values.All(v => v = true);
// Console.WriteLine("Are all the values in the list true? " + allTrue);

//task7

List<string> fruits = new List<string> { "apple", "banana", "orange" };

fruits.Remove("banana");

Console.WriteLine("Список после удаления элемента:");
foreach (var fruit in fruits)
{
    Console.WriteLine(fruit);
}
//task8
var poisk = fruits.Contains("orange");
//task9
fruits.AddRange(new[] {"lemon", "lime"});

foreach(var item in fruits)
{
    System.Console.Write(item+" ");
}

System.Console.WriteLine(" ");

//task10
List<int> numbers = new List<int>{1,2,7,4,9,3,7};
foreach (var item in numbers)
{
    Console.Write(item+" ");
}

