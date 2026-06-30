using FullCalender_core.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;

namespace FullCalender_core.Controllers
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
           // GetCalendarDataFromDatabase();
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

        public static List<CalendarEvents> GetCalendarData()
        {
            //-- this is the webmethod that you will require to create to fetch data from database
            return GetCalendarDataFromDatabase();
        }
        private static List<CalendarEvents> GetCalendarDataFromDatabase()
        {
            List<CalendarEvents> CalendarList = new List<CalendarEvents>();
            string constring = FullCalender_core.Properties.Resources.DefaultConnection;
            using (SqlConnection con = new SqlConnection(constring))
            {
                string strQuery = "Select * FROM SlotMaster where slotStatus='ACTIVE' ";
                
                using (SqlCommand cmd = new SqlCommand(strQuery, con))
                {
                    cmd.CommandType = CommandType.Text;
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {

                        DataSet ds = new DataSet();
                        // ds = ClsDAL.QueryEngine(strQuery, "SlotMaster");
                        DataTable dt = new DataTable();
                        sda.Fill(dt);
                        //dt = ds.Tables[0];
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            CalendarEvents Calendar = new CalendarEvents();
                            Calendar.slotID = Convert.ToInt32(dt.Rows[i]["slotID"]);
                            Calendar.slotDate = Convert.ToDateTime(dt.Rows[i]["slotDate"]);
                            Calendar.slotStatus = dt.Rows[i]["slotStatus"].ToString();
                            Calendar.slotStartTime = Convert.ToDateTime(dt.Rows[i]["slotStartTime"]);
                            Calendar.slotEndTime = Convert.ToDateTime(dt.Rows[i]["slotEndTime"]);

                            if (Calendar.slotStatus == "ACTIVE")
                            {
                                Calendar.color = "green";
                            }
                            else
                            {
                                // Calendar.color = "white";
                            }

                            CalendarList.Add(Calendar);
                        }
                    }
                }
            }
            return CalendarList;
        }
    }
}