using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Class9.Task2
{
    internal class Timestamps
    {
    
        private string currentPath = Directory.GetParent(Directory.GetCurrentDirectory())!.Parent!.Parent!.Parent!.FullName;   
        private string Paths = "C:\\Users\\fatimakhm\\Desktop\\Class9\\Class9\\Class8\\timestamps.txt";
        //var dateOnly = DateOnly.FromDateTime(DateTime.Now);
        private DateOnly dateOnly = DateOnly.FromDateTime(DateTime.Now);

        public void WriteTimestamps()
        {
            using (StreamWriter writer = new StreamWriter(Paths, append: true))
            {
                writer.WriteLine(dateOnly);
            }
        }
        
    }
}
