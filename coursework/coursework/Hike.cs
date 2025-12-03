using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace coursework

{
    public class Hike
    {
        [PrimaryKey, AutoIncrement] // Menjadikan ID unik dan otomatis bertambah
        public int Id { get; set; }

        public string Name { get; set; }       // Required
        public string Location { get; set; }   // Required
        public DateTime Date { get; set; }     // Required
        public bool Parking { get; set; }      // Required (Yes/No)
        public double Length { get; set; }     // Required
        public string Difficulty { get; set; } // Required
        public string Description { get; set; } // Optional
    }
}