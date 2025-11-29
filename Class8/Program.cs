

//var currentPath = Directory.GetParent(Directory.GetCurrentDirectory())!.Parent!.Parent!.Parent!.FullName;
//var filePath = Path.Combine(currentPath, "text.txt");


//string path = "C:\\Users\\fatimakhm\\Desktop\\Class9\\Class9\\Class8\\text.txt";

//Random rand = new Random();
//using (StreamWriter writer = new StreamWriter(path)) 
//{
//for (int i = 0; i < 101; i++)
//{
//    int number = rand.Next(1, 101);

//    writer.WriteLine(number);
//}
//}


////using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read))
////{
////    using var reader = new StreamReader(stream);
////    string content = reader.ReadToEnd();
////    Console.WriteLine("File content:");
////    Console.WriteLine(content);
////}

//int sum = 0;
//using StreamReader reader = new StreamReader(path);
//while (!reader.EndOfStream)
//{
//    string line = reader.ReadLine();
//    if (int.TryParse(line, out int number))
//    {
//        sum += number;
//    }
//}
//Console.WriteLine($"The sum of the numbers in the file is: {sum}");






string path = "C:\\Users\\fatimakhm\\Desktop\\Class9\\Class9\\Class8\\secondtext.txt";
DateOnly dateOnly = DateOnly.FromDateTime(DateTime.Now);
using(var StreamWriter = new StreamWriter (path))
{
    StreamWriter.WriteLine(dateOnly);
}
using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read))
{
    using var reader = new StreamReader(stream);
    string content = reader.ReadToEnd();
    Console.WriteLine("File content:");
    Console.WriteLine(content);
}

// Append current date to the file  
void WriteTimestamps()
{
    using (StreamWriter writer = new StreamWriter(path, append: true))
    {
        writer.WriteLine(dateOnly);
    }
}

using (var StreamReader = new StreamReader (path))
{
    while (!StreamReader.EndOfStream)
    {
        string line = StreamReader.ReadLine();
        if (DateOnly.TryParse(line, out DateOnly date))
        {
            Console.WriteLine($"Read date: {date}");
        }
    }
}
