using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asig05___TimeSharing_Multitasking_Actualizado
{
    public class RandomProcessGenerator
    {
        private Random random;
        private int nextPID;

        public RandomProcessGenerator()
        {
            random = new Random();
            nextPID = 1;
        }

        public Proceso GenerateProcess()
        {
            int size = random.Next(1, 11);
            int prioridad = random.Next(1, 10); // Prioridad de 1 a 10
            Proceso newProcess = new Proceso(nextPID++, size, prioridad);
            return newProcess;
        }
    }
}



