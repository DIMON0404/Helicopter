namespace SimulatorModules.Thrust
{
    public interface IThrustApply
    {
        public void ApplyThrust(Thrust thrust);
        
        public record Thrust(float ThrustValue);
    }
}