// See https://aka.ms/new-console-template for more information
using CLI_Project_Aditya.TaskTrack.Utilities;
using CLI_Project_Aditya.TaskTrack.Data;
using CLI_Project_Aditya.TaskTrack.Models;
using System.Text.Json;
using System.Text.Json.Serialization;
using CLI_Project_Aditya.TaskTrack.Services;
string input;
List<string> commands = [];

do
{
    

    Utility.InfoCommand("masukkan perintah (/help jika tidak tau): ");
    input = Console.ReadLine().ToLower().Trim();

    if (!string.IsNullOrWhiteSpace(input))
    {
        if (input == "/help" || input == "1" || input == "2" || input == "3" || input == "4" || input == "5" || input == "6" || input == "7" || input == "8")
        {
            if (input == "/help")
            {
                Utility.help(input);
            }
            else
            {
                Utility.pilihan(input);
            }
        }
        else
        {
            Utility.AlertCommand("Command tidak  valid!");
            Utility.MainCommand();
        }
        
    }
}while(input == "8");