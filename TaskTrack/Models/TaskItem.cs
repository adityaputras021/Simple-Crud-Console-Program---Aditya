using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
namespace CLI_Project_Aditya.TaskTrack.Models
{
    internal class TaskItem
    {
        
            public int? Id { get; set; }
            public string? Name { get; set; }
            public string? Description { get; set; }
            public string? Status { get; set; }
            public DateTime CreateAt { get; set; }

            public DateTime UpdateAt { get; set; }


    };



}
