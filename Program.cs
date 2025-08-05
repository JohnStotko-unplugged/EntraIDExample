// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

var AdalTokenAcquirer = new AdalTokenAcquirer();
var accessToken = await AdalTokenAcquirer.GetAzureDevOpsAccessTokenAsync();

Console.WriteLine($"Access Token: {accessToken}");
Console.WriteLine("Press any key to exit...");
Console.ReadKey();