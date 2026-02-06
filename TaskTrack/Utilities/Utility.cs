using CLI_Project_Aditya.TaskTrack.Data;
using CLI_Project_Aditya.TaskTrack.Models;
using CLI_Project_Aditya.TaskTrack.Services;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net.NetworkInformation;
using System.Text;

namespace CLI_Project_Aditya.TaskTrack.Utilities
{
    internal class Utility
    {
        public static void InfoCommand (string command)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("\n" + command);
            Console.ResetColor();
        }
        public static void AlertCommand(string command)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("\n" + command);
            Console.ResetColor();
        }
        //public static void InputCommand(string message)
        //{
        //    Console.ForegroundColor = ConsoleColor.Blue;
        //    Console.ReadLine();
        //    Console.ResetColor();
        //}


        public static void MainCommand()
        {
            Utility.InfoCommand("masukkan perintah (/help jika tidak tau): ");
            string input = Console.ReadLine().ToLower().Trim();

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
            else
            {
                Utility.MainCommand();
            }
        }

        public static void help(string input)
        {
            Utility.InfoCommand("====================================");
            Utility.InfoCommand("1. daftar tugas");
            Utility.InfoCommand("2. tambah tugas");
            Utility.InfoCommand("3. update tugas");
            Utility.InfoCommand("4. hapus tugas");
            Utility.InfoCommand("5. tugas yang ditandai");
            Utility.InfoCommand("6. tugas yang belum selesai");
            Utility.InfoCommand("7. tugas yang sedang berlangsung");
            Utility.InfoCommand("8. keluar");
            Utility.InfoCommand("====================================");
            Utility.AlertCommand("jawab dengan angka");

            Utility.pilihan("0");
        }
        public static void pilihan(string input)
        {
            switch (input)
            {
                case "0":
                    Utility.InfoCommand("pilih menu: ");
                    input = Console.ReadLine().ToLower().Trim();

                    if (input != null || input != "")
                    {
                        Utility.pilihan(input);
                    }
                    break;
                case "1":
                    FileService.ViewAll();
                    break;

                case "2":
                    Utility.ADD();
                    break;

                case "3":
                    Utility.UPDATE();
                    break;

                case "4":
                    Utility.DELETE();
                    break;
            }
        }

       public static void ADD()
        {
            Utility.InfoCommand("nama tugas: ");
            string nama = Console.ReadLine().Trim();
            Utility.InfoCommand("deskripsi tugas: ");
            string deskripsi = Console.ReadLine().Trim();
            Utility.InfoCommand("status: ");
            string status = Console.ReadLine().Trim();
            Console.WriteLine();
            string update = Console.ReadLine().Trim();
            Console.WriteLine();
            TaskItem tambah = new TaskItem
            {
                Name = nama,
                Description = deskripsi,
                Status = status,
                UpdateAt = DateTime.Now,
                CreateAt = DateTime.Now,
            };
            FileService.Add(tambah);
        }

        public static void UPDATE()
        {
            Utility.InfoCommand("id tugas: ");
            int id = int.Parse(Console.ReadLine().Trim());
            Utility.InfoCommand("nama tugas: ");
            string nama = Console.ReadLine().Trim();
            Utility.InfoCommand("deskripsi tugas: ");
            string deskripsi = Console.ReadLine().Trim();
            Utility.InfoCommand("status: ");
            string status = Console.ReadLine().Trim();
            Console.WriteLine();
            string update = Console.ReadLine().Trim();
            Console.WriteLine();
            TaskItem taskUpdate = new TaskItem
            {
                Name = nama,
                Description = deskripsi,
                Status = status
            };
            FileService.Update(id, taskUpdate);
        }

        public static void DELETE()
        {
            Utility.InfoCommand("id tugas: ");
            int id = int.Parse(Console.ReadLine().Trim());

            Utility.AlertCommand("apakah anda yakin? (y/n) ");
            string yakin = Console.ReadLine().Trim();

            if (yakin == "y")
            {
                FileService.Delete(id);
            }
            else
            {
                Utility.InfoCommand("operasi dibatalkan");
                Utility.MainCommand();
            }


            FileService.Delete(id);
        }
    }
}
