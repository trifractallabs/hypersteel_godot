using Godot;

namespace Hypersteel.Entity.NpcAI.Brain;

public enum AimQuality
{
    Stupid,          // linear, no lead; hitscan aims 0.1s behind
    PoorTraining,    // aims at current position, ignores drop and velocity
    Military,        // velocity + drop, 46% less spread
    AdvancedMil,     // + acceleration, splash/bounce banking, 70% less spread
    SpecOps,         // + wind (1 zone), 2-bank, 80% less spread
    Inhuman,         // + weak-spot bias, 4 wind zones, 3-bank, 90% less spread
    Godlike          // free cone, 8 wind zones, 5-bank, 98% less spread
}

/// <summary>
/// Aim formulas only. Spread is weapon rise / barrel random (sway, hands, wind).
/// Not shotgun pellet divergence.
/// </summary>
public static class AimQualityUtil
{
    public static float SpreadReduction(AimQuality q) => q switch
    {
        AimQuality.Stupid => 0f,
        AimQuality.PoorTraining => 0f,
        AimQuality.Military => 0.46f,
        AimQuality.AdvancedMil => 0.70f,
        AimQuality.SpecOps => 0.80f,
        AimQuality.Inhuman => 0.90f,
        AimQuality.Godlike => 0.98f,
        _ => 0f
    };

    public static int MaxWindZones(AimQuality q) => q switch
    {
        AimQuality.SpecOps => 1,
        AimQuality.Inhuman => 4,
        AimQuality.Godlike => 8,
        _ => 0
    };

    public static int MaxBanks(AimQuality q) => q switch
    {
        AimQuality.AdvancedMil => 1,
        AimQuality.SpecOps => 2,
        AimQuality.Inhuman => 3,
        AimQuality.Godlike => 5,
        _ => 0
    };

    /// <summary>
    /// Core intercept. Returns the point the muzzle should track.
    /// Higher qualities add acceleration, drop, and optional bounce banking.
    /// </summary>
    public static bool Solve(
        AimQuality quality,
        Vector3 shooter, Vector3 currentForward,
        Vector3 target, Vector3 targetVel, Vector3 targetAccel,
        float muzzle, float turnRateRadPerSec, float g,
        float windX, float windZ,   // simple 2D wind; higher tiers use more zones later
        int bounceCount,
        float restitution,
        out Vector3 aimPoint,
        out float time)
    {
        aimPoint = target;
        time = 0f;

        switch (quality)
        {
            case AimQuality.Stupid:
                // hitscan: aim where they were 0.1s ago; projectiles just point at current
                aimPoint = target - targetVel * 0.1f;
                time = 0.1f;
                return true;

            case AimQuality.PoorTraining:
                aimPoint = target;
                time = (target - shooter).Length() / Mathf.Max(muzzle, 1f);
                return true;

            case AimQuality.Military:
            case AimQuality.AdvancedMil:
            case AimQuality.SpecOps:
            case AimQuality.Inhuman:
            case AimQuality.Godlike:
                return SolveWithLead(
                    quality, shooter, currentForward,
                    target, targetVel, targetAccel,
                    muzzle, turnRateRadPerSec, g,
                    windX, windZ, bounceCount, restitution,
                    out aimPoint, out time);

            default:
                return false;
        }
    }

    static bool SolveWithLead(
        AimQuality quality,
        Vector3 shooter, Vector3 currentForward,
        Vector3 target, Vector3 targetVel, Vector3 targetAccel,
        float muzzle, float turnRateRadPerSec, float g,
        float windX, float windZ,
        int bounceCount, float restitution,
        out Vector3 aimPoint, out float time)
    {
        aimPoint = target;
        time = 0f;

        // seed with constant-velocity intercept
        if (!AimLead.Flat(shooter, target, targetVel, muzzle, out var seed, out var flight))
            return false;

        const int maxIter = 5;
        var guess = seed;
        for (int i = 0; i < maxIter; i++)
        {
            var toGuess = (guess - shooter).Normalized();
            var angle = currentForward.AngleTo(toGuess);
            var turnTime = turnRateRadPerSec > 0f ? angle / turnRateRadPerSec : 0f;
            var total = flight + turnTime;

            // acceleration only for AdvancedMil and above
            Vector3 future = target + targetVel * total;
            if (quality >= AimQuality.AdvancedMil)
                future += 0.5f * targetAccel * total * total;

            // gravity drop
            future += Vector3.Up * (0.5f * g * total * total);

            // simple wind bias (higher tiers can sample more zones later)
            if (quality >= AimQuality.SpecOps)
            {
                var wind = new Vector3(windX, 0f, windZ);
                future += wind * total * total * 0.5f;
            }

            if (!AimLead.Flat(shooter, future, Vector3.Zero, muzzle, out guess, out flight))
                return false;

            if (i > 1 && (guess - aimPoint).LengthSquared() < 0.04f)
                break;
            aimPoint = guess;
            time = flight + turnTime;
        }

        // bounce banking for AdvancedMil+
        int banks = Mathf.Min(bounceCount, MaxBanks(quality));
        if (banks > 0 && quality >= AimQuality.AdvancedMil)
        {
            if (TryBank(shooter, aimPoint, muzzle, g, restitution, banks, out var banked))
                aimPoint = banked;
        }

        return true;
    }

    static bool TryBank(Vector3 shooter, Vector3 desired, float muzzle, float g, float restitution, int banks, out Vector3 aimPoint)
    {
        // very simple: reflect the velocity vector off a flat floor (y=0) the requested number of times
        // and return the first-bounce aim direction that would land near desired after N banks
        aimPoint = desired;
        var dir = (desired - shooter).Normalized();
        var vel = dir * muzzle;
        var pos = shooter;

        for (int i = 0; i < banks; i++)
        {
            if (vel.Y >= -0.1f) break;
            var tFloor = -pos.Y / vel.Y;
            if (tFloor <= 0f) break;
            pos += vel * tFloor;
            vel.Y *= -restitution;
        }

        aimPoint = pos;
        return true;
    }

    /// <summary>Apply the quality's spread reduction to a raw barrel spread (radians or degrees).</summary>
    public static float ApplySpread(AimQuality q, float rawSpread)
        => rawSpread * (1f - SpreadReduction(q));
}
