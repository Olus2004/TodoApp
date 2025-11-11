using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Xml.Linq;
using TodoApp.Db.Models;

namespace TodoApp.Db
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            using var TodoAppContext = new TodoAppContext();
            var viewAll = from tasks in TodoAppContext.TodoTasks
                          select tasks;
            viewAll.ToList().ForEach(task => {Console.WriteLine($"Mã ID Task: {task.TaskId}, Tên Task: {task.Title}");});
        }

    }
    
}