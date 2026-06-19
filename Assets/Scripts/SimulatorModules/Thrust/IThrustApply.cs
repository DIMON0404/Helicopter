namespace SimulatorModules.Thrust
{
    public interface IThrustApply
    {
        public void ApplyThrust(Thrust thrust);
        
        public sealed record Thrust(float ThrustValue, float ThrustNormalized);
    }
}