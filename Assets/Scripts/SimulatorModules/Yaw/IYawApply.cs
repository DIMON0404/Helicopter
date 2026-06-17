namespace SimulatorModules.Yaw
{
    public interface IYawApply
    {
        public void ApplyYaw(Yaw yaw);
        
        public sealed record Yaw(float YawValue);
    }
}