using ParticleLibrary.Core.V3.Particles;
using SystemVector2 = System.Numerics.Vector2;


namespace Redemption.Particles
{
    public class ImpactParticleBehavior : Behavior<ParticleInfo>
    {
        public override string Texture { get; } = "Redemption/Textures/Spotlight";
        //info.Data[0] : opacity peak
        //info.Data[1] : opacity peak sharpness
        //info.Data[2] : Y scale
        //info.Data[3] : pauseTimer
        //info.Data[4] : max pause time
        public override void Initialize(ref ParticleInfo info)
        {
            float timer = info.Time;
            float progress = 1 - timer / info.Duration;

            float x = (progress - info.Data[0]) * info.Data[1];
            float opacity = 1 / (1 + x * x);

            float ScaleX = info.InitialScale.X * (1 + 1 * progress);
            float ScaleY = info.InitialScale.Y * opacity;
            info.Scale = new SystemVector2(ScaleX, ScaleY * info.Data[2]);

            info.Color = info.InitialColor * (1 - progress);
        }
        public override void Update(ref ParticleInfo info)
        {
            if (--info.Data[3] <= 0)
            {
                float timer = info.Time;
                float progress = 1 - timer / info.Duration;

                float x = (progress - info.Data[0]) * info.Data[1];
                float opacity = 1 / (1 + x * x);

                float ScaleX = info.InitialScale.X * (1 + 1 * progress);
                float ScaleY = info.InitialScale.Y * opacity;
                info.Scale = new SystemVector2(ScaleX, ScaleY * info.Data[2]);

                info.Color = info.InitialColor * (1 - progress);
                info.Position += info.Velocity;
                info.Time--;
            }
            else
            {
                info.Position += info.Velocity / info.Data[4];
            }
        }
    }
}
