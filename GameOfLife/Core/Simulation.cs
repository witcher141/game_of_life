using GameOfLife.Core;
using GameOfLife.Rules;

namespace GameOfLife.Core
{
    public class Simulation
    {
        private Field field;
        private ILifeRule rule;
        private INeighborhoodStrategy neighborhood;
        
        public uint CurrentGeneration { get; private set; }
        public bool IsRunning { get; private set; }
        
        
        public Simulation(Field field, ILifeRule rule, INeighborhoodStrategy neighborhood)
        {
            this.field = field ?? throw new Exception(nameof(field));
            this.rule = rule ?? throw new Exception(nameof(rule));
            this.neighborhood = neighborhood ?? throw new Exception(nameof(neighborhood));
            CurrentGeneration = 0;
            IsRunning = false;
        }
        
        public void Start() => IsRunning = true;
        public void Pause() => IsRunning = false;
        
        public void NextStep()
        {
            if (!IsRunning) return;
            
            field.Step(rule, neighborhood);
            CurrentGeneration++;
        }
        
        public void RunSteps(int steps)
        {
            for (int i = 0; i < steps; i++)
            {
                NextStep();
            }
        }
        
        public Field GetField() => field;
        
        public void Reset(Field newField)
        {
            field = newField;
            CurrentGeneration = 0;
        }
    }
}