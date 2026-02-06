using CLI_Project_Aditya.TaskTrack.Models;
using CLI_Project_Aditya.TaskTrack.Utilities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace CLI_Project_Aditya.TaskTrack.Services
{

    internal class FileService
    {
        private static string filePath = "Data.json";

        private static int GetNextId()
        {
            List<TaskItem> tasks = GetAll();

            if (tasks.Count == 0)
                return 1; 

            return (int)tasks.Max(t => t.Id) + 1; 
        }

        public static List<TaskItem> GetAll()
        {
            try
            {
                if (File.Exists(filePath))
                {
                    string jsonData = File.ReadAllText(filePath);

                    if (string.IsNullOrWhiteSpace(jsonData))
                    {
                        return new List<TaskItem>();
                    }

                    return JsonSerializer.Deserialize<List<TaskItem>>(jsonData) ?? new List<TaskItem>();
                }
                return new List<TaskItem>();
            }
            catch
            {
                File.WriteAllText(filePath, "[]");
                return new List<TaskItem>();
            }
            
        }

        public static bool Add(TaskItem messageadd)
        {
            try
            {
                List<TaskItem> tasks = GetAll(); 

                messageadd.Id = GetNextId();

                tasks.Add(messageadd);

                string jsonString = JsonSerializer.Serialize(tasks, new JsonSerializerOptions
                {
                    WriteIndented = true
                });

                File.WriteAllText(filePath, jsonString);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"=== Berhasil! Id: {messageadd.Id} ===");
                Console.ResetColor();
                Utility.MainCommand();

                return false;

            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"=== Gagal: {ex.Message} ===");
                Console.ResetColor();
                Utility.MainCommand();

                return false;

            }

        }

        public static bool Update(int id, TaskItem updatedTask)
        {
            try
            {
                List<TaskItem> tasks = GetAll();

                TaskItem? existingTask = tasks.FirstOrDefault(t => t.Id == id);

                if (existingTask == null)
                {
                    Utility.AlertCommand("Id tugas tidak ditemukan!");
                }

                existingTask.Name = updatedTask.Name;
                existingTask.Description = updatedTask.Description;
                existingTask.Status = updatedTask.Status;
                existingTask.UpdateAt = DateTime.Now; 

                string jsonString = JsonSerializer.Serialize(tasks, new JsonSerializerOptions
                {
                    WriteIndented = true
                });

                File.WriteAllText(filePath, jsonString);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"=== Tugas berhasil diupdate! ===");
                Console.ResetColor();
                Utility.MainCommand();

                return false;

            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"=== Gagal: {ex.Message} ===");
                Console.ResetColor();
                Utility.MainCommand();

                return false;

            }

        }

        public static bool Delete(int id)
        {
            try
            {
                List<TaskItem> tasks = GetAll();

                TaskItem? taskToDelete = tasks.FirstOrDefault(t => t.Id == id);

                if (taskToDelete == null)
                {
                    Utility.AlertCommand("Id tugas tidak ditemukan!");
                }

                tasks.Remove(taskToDelete);

                string jsonString = JsonSerializer.Serialize(tasks, new JsonSerializerOptions
                {
                    WriteIndented = true
                });

                File.WriteAllText(filePath, jsonString);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"=== Tugas berhasil dihapus! ===");
                Console.ResetColor();
                Utility.MainCommand();

                return false;

            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"=== Gagal: {ex.Message} ===");
                Console.ResetColor();
                Utility.MainCommand();

                return false;

            }

        }

        public static void ViewAll()
        {
            List<TaskItem> tasks = GetAll();

            if (tasks.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("=== Tidak ada data ===");
                Console.ResetColor();

                Utility.pilihan("0");
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n=== Daftar Task ===");
            Console.ResetColor();

            foreach (var task in tasks)
            {
                Console.WriteLine($"\n Name        : {task.Name}");
                Console.WriteLine($" Description : {task.Description}");
                Console.WriteLine($" Status      : {task.Status}");
                Console.WriteLine($" Created     : {task.CreateAt}");
                Console.WriteLine($" Updated     : {task.UpdateAt}");
            }
            Utility.MainCommand();
        }
    }
}
