using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarLogApp.Models
{
    public class Car
    {
        public Guid Id { get; set; }
        public string Make { get; set; } //Марка
        public string Model { get; set; } //Модель
        public int Year { get; set; } //Рік випуску
        public string Color { get; set; } //Колір
        public double FuelTank { get; set; } //Об'єм паливного бака
        public string LicensePlate { get; set; } //Номерний знак
        public string VIN { get; set; } //Ідентифікаційний номер транспортного засобу
        public string TypeOfFuelSource { get; set; } //Тип джерела палива (бензин, дизель, електро,
                                                     //гібрид)
        public string? TypeOfVIN { get; set; } //Тип VIN , але ця частина не є обовязковою і
                                               //може бути = null(наприклад, 17-значний)
        public DateTime DateOfLastMaintenance { get; set; } //Дата останнього технічного обслуговуваня


    }
}