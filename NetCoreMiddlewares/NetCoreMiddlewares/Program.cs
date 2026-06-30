using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!"); // routing

app.Use(async (context,next) => { 
 await context.Response.WriteAsync("Hello welcome to first middleware");
    await next();

    // this line will execute when  all middleware will execute and return here.
    int a = 0;
   await context.Response.WriteAsync("hh - "+a++);
});

app.Run(async (context) =>
{
    await context.Response.WriteAsync("\n Hello welcome to second middleware (by run )");
});

//app.Run(async (context) => { 
// await context.Response.WriteAsync("Hello welcome to second middleware");  
////// this line of code will not execute , app.run middleware is the end of the request there is no concept of next calling.
//});

app.Run();


//we can write multiple run middleware but first run will be the last , because there is no concept of next. 