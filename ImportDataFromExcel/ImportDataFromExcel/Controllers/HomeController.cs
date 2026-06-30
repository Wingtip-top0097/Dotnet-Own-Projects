using ExcelDataReader;
using ImportDataFromExcel.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Diagnostics;

namespace ImportDataFromExcel.Controllers
{
	public class HomeController : Controller
	{
		private readonly ILogger<HomeController> _logger;

		public HomeController(ILogger<HomeController> logger)
		{
			_logger = logger;
		}

		public IActionResult Index()
		{
			var result = ReadData();
			return View();
		}

		public IActionResult Privacy()
		{
			return View();
		}

		[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
		public IActionResult Error()
		{
			return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
		}
		private DataTable ReadData()
		{
			var filePath = Path.Combine(Directory.GetCurrentDirectory()+"/ExcelFile/importDotnetTest.xlsx");
			var dataTable = new DataTable();
			using (FileStream stream = System.IO.File.Open(filePath, FileMode.Open, FileAccess.Read))
			{
				IExcelDataReader excelReader;
				if (Path.GetExtension(filePath).ToUpper() == ".XLSX")
				{
					excelReader = ExcelReaderFactory.CreateBinaryReader(stream);
				}
				else
				{
					excelReader = ExcelReaderFactory.CreateOpenXmlReader(stream);
				}

				var result = excelReader.AsDataSet();
				excelReader = ExcelReaderFactory.CreateReader(stream);

				var conf = new ExcelDataSetConfiguration
				{
					ConfigureDataTable = _ => new ExcelDataTableConfiguration
					{
						UseHeaderRow = true
					}

				};
				var dataSet = excelReader.AsDataSet(conf);
				dataTable = dataSet.Tables[0];
				dataTable.Rows.RemoveAt(0);
			}
			return dataTable;

		}
	}
}