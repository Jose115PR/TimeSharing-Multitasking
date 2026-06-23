/*Universidad Interamericana de Puerto Rico Bayamon
                                Nombre de la clase: COMP3500.OPERATING SYSTEMS
                                Nombre del Profesor: Jose Rodriguez Ortega
                                Asig05___TimeSharing_Multitasking                               
                                Nombre del estudiante: Jose G. Hernandez Roman
                                Numero estudiantil: Y00594285
                                Ultima actualizacion de la asignacion: 4 / 07 / 2025 9:50pm
                                Dia limite de la asignacion 4/08/2025

                                                  Aviso
                        Esta asignacion me ayudo un profesor llamado Nelliud Torre de la univerdidad de UPR 
                        Tambien utilize W3school y  tutorialspoint.com
                        
*/
namespace Asig05___TimeSharing_Multitasking_Actualizado
{
    public partial class Form1 : Form
    {
        private CPU cpu;
        private Queue<Proceso> dispatcher;
        private List<Proceso> finishedProcesses;
        private RandomProcessGenerator processGenerator;

        public Form1()
        {
            InitializeComponent();

            cpu = new CPU();
            dispatcher = new Queue<Proceso>();
            finishedProcesses = new List<Proceso>();
            processGenerator = new RandomProcessGenerator();

            // Se añaden procesos al dispatcher de inicio
            for (int i = 0; i < 5; i++)
            {
                AddProcessToDispatcher();
            }

            UpdateDispatcher();
            UpdateCPU();
            UpdateFinished();
        }

        private void btnClockTick_Click(object sender, EventArgs e)
        {
            ClockTick();

            // Si la CPU está libre, añadir un nuevo proceso
            if (cpu.IsIdle())
            {
                AddProcessToDispatcher();
            }

            // Ordenar el dispatcher por prioridad de menor a mayor
            UpdateDispatcher();

            // Actualizar la CPU y los procesos terminados
            UpdateCPU();
            UpdateFinished();
        }

        private void ClockTick()
        {
            // Si la CPU está libre, cargar un proceso del dispatcher
            if (cpu.IsIdle())
            {
                if (dispatcher.Count > 0)
                {
                    // Ordenar los procesos por prioridad (de menor a mayor)
                    var sortedDispatcher = dispatcher.OrderBy(p => p.Prioridad).ToList();
                    Proceso nextProcess = sortedDispatcher.First();
                    dispatcher = new Queue<Proceso>(sortedDispatcher.Skip(1)); // aqui actualiza la fila :) 

                    cpu.loadProcess(nextProcess);
                }
            }

            cpu.Ejecutar();

            // Si el proceso termina se mueve a finishedProcesses
            if (cpu.IsProcessFinished())
            {
                Proceso finishedProcess = cpu.unloadProcess();
                finishedProcesses.Add(finishedProcess);
            }
        }

        private void AddProcessToDispatcher()
        {
            Proceso newProcess = processGenerator.GenerateProcess();
            dispatcher.Enqueue(newProcess);
        }

        private void UpdateDispatcher()
        {
            lstDispatcher.Items.Clear();

            // Ordenar el dispatcher por prioridad antes de mostrarlo
            var sortedDispatcher = dispatcher.OrderBy(p => p.Prioridad).ToList();
            foreach (Proceso p in sortedDispatcher)
            {
                lstDispatcher.Items.Add(p.ToString());
            }
        }

        private void UpdateCPU()
        {
            lstCPU.Items.Clear();
            Proceso current = cpu.GetCurrentProcess();
            if (current != null)
            {
                lstCPU.Items.Add(current.ToString());
            }
            else
            {
                lstCPU.Items.Add("CPU libre");
            }
        }

        private void UpdateFinished()
        {
            lstFinished.Items.Clear();
            foreach (Proceso p in finishedProcesses)
            {
                // Mostrar el tiempo total de ejecución
                lstFinished.Items.Add($"{p} | Tiempo Total: {p.TiempoTotal} ticks");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
           
            Application.Exit();
        }

    }
}
