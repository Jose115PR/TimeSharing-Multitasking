using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asig05___TimeSharing_Multitasking_Actualizado
{
    public class CPU
    {
        private Proceso currentProcess;

        public void Ejecutar()
        {
            if (currentProcess != null)
            {
                currentProcess.incrementProgramCounter();
            }
        }

        public int getProgramCounter()
        {
            return currentProcess != null ? currentProcess.ProgramCounter : -1;
        }

        public void loadProcess(Proceso p)
        {
            currentProcess = p;
            p.TickInicio = Environment.TickCount; // Guardamos el tiempo de inicio XD
        }

        public Proceso unloadProcess()
        {
            Proceso temp = currentProcess;
            currentProcess.TickFin = Environment.TickCount; // Guardamos el tiempo final
            currentProcess = null;
            return temp;
        }

        public bool IsIdle()
        {
            return currentProcess == null;
        }

        public bool IsProcessFinished()
        {
            if (currentProcess == null)
            {
                return false;
            }

            return currentProcess.ProgramCounter >= currentProcess.Size;
        }

        public Proceso GetCurrentProcess()
        {
            return currentProcess;
        }
    }
}
