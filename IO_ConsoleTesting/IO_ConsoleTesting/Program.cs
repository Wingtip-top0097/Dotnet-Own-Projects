// See https://aka.ms/new-console-template for more information


//-------------------------------------------- DirectoryInfo Example :  Create directory --------------------------
// providing directory name with complete path
//DirectoryInfo directoryInfo = new DirectoryInfo(@"C:\DirectoryInfoTest");
//try
//{
//	if (directoryInfo.Exists)
//	{
//		Console.WriteLine("Directory already Created");
//		return;
//	}
//	directoryInfo.Create();
//    Console.WriteLine("Directory Created Successfully");

//}
//catch (Exception e)
//{
//    Console.WriteLine($"{e.Message}");

//}

//-------------------------------------------- DirectoryInfo Example :  Delete directory --------------------------

//DirectoryInfo directoryInfo = new DirectoryInfo(@"C:\DirectoryInfoTest");

//try
//{

//    directoryInfo.Delete();
//    Console.WriteLine("Directory Deleted Successfully");

//}
//catch (Exception e)
//{
//    Console.WriteLine($"Exception - {e.Message}");

//}

//-------------------------------------------- DirectoryInfo Example :  Move directory --------------------------
DirectoryInfo directoryInfo = new DirectoryInfo(@"C:\subDirectoryInfo");

try
{

    if (!directoryInfo.Exists)
    {
        directoryInfo.Create();
        Console.WriteLine("Directory Created Successfully");
    }
    directoryInfo.MoveTo(@"C:\DirectoryInfoTest\subDirectoryInfo");

    Console.WriteLine("Directory Moved Successfully");

}
catch (Exception e)
{
    Console.WriteLine($"Exception - {e.Message}");

}