using System;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

Console.WriteLine("Versioni i runtime: " + Environment.Version);

//Connection string ndodhet ne user secrets
IConfiguration configuation = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .Build();

string connectionString = configuation.GetConnectionString("StudentDB")
    ?? throw new InvalidOperationException("Nuk u gjet connection string");

//Lidhemi me SQL Server 
try
{
    using SqlConnection connection = new SqlConnection(connectionString);
    connection.Open();

    //Ekzekutojme query per te dhene nr te studenteve
    string query = "SELECT COUNT(*) FROM Studentet";
    using SqlCommand command = new SqlCommand(query, connection);

    int numriStudenteve = Convert.ToInt32(command.ExecuteScalar());
    Console.WriteLine("Number of students: " + numriStudenteve);
}
catch (Exception e)
{
    Console.WriteLine("Deshtoi lidhja me db");
    Console.WriteLine(e.Message);
}
