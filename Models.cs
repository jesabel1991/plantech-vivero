// Core Data Models for PLANTECH Vivero System

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PLANTECH.Vivero.Models
{
    public class Plant
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }
        public DateTime PlantingDate { get; set; }
    }

    public class Gardener
    {
        [Key]
        public int Id { get; set; }
        public string FullName { get; set; }
        public string ContactInfo { get; set; }
        public List<Plant> Plants { get; set; }
    }

    public class MaintenanceRecord
    {
        [Key]
        public int Id { get; set; }
        public int PlantId { get; set; }
        public DateTime MaintenanceDate { get; set; }
        public string ActionsTaken { get; set; }

        public Plant Plant { get; set; }
    }
}