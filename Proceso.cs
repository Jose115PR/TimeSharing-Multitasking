using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asig05___TimeSharing_Multitasking_Actualizado
{
    public class Proceso
    {
        public int PID { get; set; }
        public int Size { get; set; }
        public int Prioridad { get; set; }
        public int ProgramCounter { get; set; }
        public int TickInicio { get; set; }
        public int TickFin { get; set; }

        // Propiedad para calcular el tiempo total que duró el proceso en ejecución
        public int TiempoTotal => TickFin - TickInicio;

        public Proceso(int pid, int size, int prioridad)
        {
            PID = pid;
            Size = size;
            Prioridad = prioridad;
            ProgramCounter = 0;
        }

        public void incrementProgramCounter()
        {
            ProgramCounter++;
        }

        public override string ToString()
        {
            return $"PID: {PID}, Size: {Size}, Prioridad: {Prioridad}, PC: {ProgramCounter}";
        }
    }
}
