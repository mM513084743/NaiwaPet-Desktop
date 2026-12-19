using System;
using System.Windows;

namespace MilkFrog
{
    internal sealed class PetPhysics
    {
        Vector velocity;
        Point sample, position;
        double sampledAt, impact;
        public bool Active { get; private set; }
        public double Squash { get; private set; }

        public void Stop()
        {
            Active = false;
            velocity = new Vector();
            impact = Squash = 0;
        }

        public void Grab(Point p, double now)
        {
            Stop();
            sample = p;
            sampledAt = now;
        }

        public void Track(Point p, double now)
        {
            double dt = now - sampledAt;
            if (dt < .006) return;
            Vector speed = (p - sample) / dt;
            // Smooth over time so a single short mouse event cannot launch the pet.
            double weight = 1 - Math.Exp(-dt / .035);
            velocity += (speed - velocity) * weight;
            sample = p;
            sampledAt = now;
        }

        public bool Release(Point p, double now)
        {
            // Only a fast flick at release counts. Height never triggers gravity.
            velocity *= Math.Max(0, Math.Min(1, (.085 - (now - sampledAt)) / .055));
            if (velocity.Length < 850) return false;
            if (velocity.Length > 2100) velocity *= 2100 / velocity.Length;
            position = p;
            return Active = true;
        }

        void Hit(double speed)
        {
            if (Math.Abs(speed) > 120) impact = Math.Sign(speed) * Math.Min(.135, Math.Abs(speed) / 10000);
        }

        public Point Advance(double dt, Rect bounds)
        {
            // Integrate small steps so a slow render frame cannot skip a bounce.
            for (double left = Math.Min(.1, dt); left > 0 && Active;)
            {
                double h = Math.Min(left, 1.0 / 120);
                left -= h;
                impact *= Math.Exp(-16 * h);
                velocity.X *= Math.Exp(-1.1 * h);
                velocity.Y += 2400 * h;
                position += velocity * h;
                if (position.X < bounds.Left || position.X > bounds.Right)
                {
                    position.X = Math.Max(bounds.Left, Math.Min(bounds.Right, position.X));
                    Hit(-Math.Abs(velocity.X));
                    velocity.X *= -.62;
                }
                if (position.Y < bounds.Top)
                {
                    position.Y = bounds.Top;
                    Hit(Math.Abs(velocity.Y));
                    velocity.Y = Math.Abs(velocity.Y) * .5;
                }
                if (position.Y >= bounds.Bottom)
                {
                    position.Y = bounds.Bottom;
                    Hit(Math.Abs(velocity.Y));
                    velocity.Y = velocity.Y > 155 ? -.46 * velocity.Y : 0;
                    velocity.X *= .8;
                    if (velocity.Y == 0 && Math.Abs(velocity.X) < 14 && Math.Abs(impact) < .003)
                        Stop();
                }
                Squash = impact;
            }
            return position;
        }
    }
}
