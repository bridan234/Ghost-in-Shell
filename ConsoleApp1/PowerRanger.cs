using System;

namespace ConsoleApp1;

public sealed class PowerRanger
{
    public string RangerName { get; init; } = "Default";
    public string MissionBrief { get; init; } = string.Empty;

    // Morphin speed (typing)
    public int MinMorphSpeed { get; init; } = 100;
    public int MaxMorphSpeed { get; init; } = 300;
    public double FumbleRate { get; init; } = 0.03;
    public double RetreatRate { get; init; } = 0.05;

    // Patrol patterns (activity)
    public int MinPatrolInterval { get; init; } = 5000;
    public int MaxPatrolInterval { get; init; } = 120000;
    public double RegroupChance { get; init; } = 0.15;
    public int MinRegroupTime { get; init; } = 10000;
    public int MaxRegroupTime { get; init; } = 180000;

    // Zord range (mouse)
    public int MinZordRange { get; init; } = 50;
    public int MaxZordRange { get; init; } = 800;
    public double CombatStanceChance { get; init; } = 0.3;

    // Battle tactics (interaction)
    public double PowerTransferChance { get; init; } = 0.25;
    public double ScanHorizonChance { get; init; } = 0.4;
    public double SummonWeaponChance { get; init; } = 0.1;
    public double LockOnTargetChance { get; init; } = 0.2;

    // Ranger training (work patterns)
    public double AttackDefendRatio { get; init; } = 0.7;
    public double ZordSyncRate { get; init; } = 0.4;
    public int MinPowerBurst { get; init; } = 5;
    public int MaxPowerBurst { get; init; } = 20;

    // Morphin Grid connection (circadian rhythm)
    public bool MorphinGridConnected { get; init; } = true;

    // Morphin Level (detection difficulty 1-10)
    public int MorphinLevel { get; init; } = 5;

    public static PowerRanger Putty() => new()
    {
        RangerName = "Putty Patroller",
        MissionBrief = "Mechanical patterns, no typos, perfect timing - should be flagged immediately",
        MinMorphSpeed = 50,
        MaxMorphSpeed = 100,
        FumbleRate = 0.0,
        RetreatRate = 0.0,
        MinPatrolInterval = 1000,
        MaxPatrolInterval = 3000,
        RegroupChance = 0.0,
        PowerTransferChance = 0.0,
        ScanHorizonChance = 0.1,
        MorphinGridConnected = false,
        MorphinLevel = 1
    };

    public static PowerRanger GreenRanger() => new()
    {
        RangerName = "Green Ranger",
        MissionBrief = "Learning, makes mistakes, slower, copies from Stack Overflow frequently",
        MinMorphSpeed = 150,
        MaxMorphSpeed = 500,
        FumbleRate = 0.08,
        RetreatRate = 0.12,
        MinPatrolInterval = 3000,
        MaxPatrolInterval = 180000,
        RegroupChance = 0.35,
        MinRegroupTime = 15000,
        MaxRegroupTime = 300000,
        PowerTransferChance = 0.6,
        ScanHorizonChance = 0.7,
        ZordSyncRate = 0.3,
        MorphinGridConnected = true,
        MorphinLevel = 7
    };

    public static PowerRanger RedRanger() => new()
    {
        RangerName = "Red Ranger",
        MissionBrief = "Experienced, fast typing, efficient, uses keyboard shortcuts heavily",
        MinMorphSpeed = 80,
        MaxMorphSpeed = 200,
        FumbleRate = 0.04,
        RetreatRate = 0.06,
        MinPatrolInterval = 2000,
        MaxPatrolInterval = 90000,
        RegroupChance = 0.20,
        MinRegroupTime = 5000,
        MaxRegroupTime = 120000,
        PowerTransferChance = 0.35,
        ScanHorizonChance = 0.5,
        ZordSyncRate = 0.7,
        MinPowerBurst = 10,
        MaxPowerBurst = 40,
        MorphinGridConnected = true,
        MorphinLevel = 8
    };

    public static PowerRanger GoldRanger() => new()
    {
        RangerName = "Gold Ranger",
        MissionBrief = "Under pressure, multitasking, irregular patterns, frequent interruptions",
        MinMorphSpeed = 100,
        MaxMorphSpeed = 600,
        FumbleRate = 0.10,
        RetreatRate = 0.15,
        MinPatrolInterval = 500,
        MaxPatrolInterval = 60000,
        RegroupChance = 0.40,
        MinRegroupTime = 2000,
        MaxRegroupTime = 45000,
        PowerTransferChance = 0.50,
        ScanHorizonChance = 0.3,
        SummonWeaponChance = 0.15,
        MorphinGridConnected = true,
        MorphinLevel = 9
    };

    public static PowerRanger BlackRanger() => new()
    {
        RangerName = "Black Ranger",
        MissionBrief = "Works late hours, more active at night, slower during day",
        MinMorphSpeed = 100,
        MaxMorphSpeed = 300,
        FumbleRate = 0.05,
        RetreatRate = 0.07,
        MinPatrolInterval = 4000,
        MaxPatrolInterval = 150000,
        RegroupChance = 0.25,
        PowerTransferChance = 0.30,
        ScanHorizonChance = 0.45,
        MorphinGridConnected = true,
        MorphinLevel = 8
    };

    public static PowerRanger WhiteRanger() => new()
    {
        RangerName = "White Ranger",
        MissionBrief = "Advanced evasion: variable patterns, simulated fatigue, realistic errors",
        MinMorphSpeed = 90,
        MaxMorphSpeed = 400,
        FumbleRate = 0.05,
        RetreatRate = 0.08,
        MinPatrolInterval = 3000,
        MaxPatrolInterval = 120000,
        RegroupChance = 0.18,
        MinRegroupTime = 8000,
        MaxRegroupTime = 150000,
        PowerTransferChance = 0.30,
        ScanHorizonChance = 0.45,
        LockOnTargetChance = 0.25,
        ZordSyncRate = 0.5,
        MorphinGridConnected = true,
        MorphinLevel = 10
    };

    public double GetMorphinEnergy(DateTime currentTime)
    {
        if (!MorphinGridConnected)
            return 1.0;

        int hour = currentTime.Hour;

        double energy = hour switch
        {
            >= 0 and < 6 => 0.3,
            >= 6 and < 9 => 0.6,
            >= 9 and < 12 => 1.0,
            >= 12 and < 14 => 0.8,
            >= 14 and < 17 => 0.9,
            >= 17 and < 20 => 0.7,
            >= 20 and < 24 => 0.5,
            _ => 0.5
        };

        if (RangerName == "Black Ranger")
        {
            energy = hour switch
            {
                >= 0 and < 4 => 0.9,
                >= 4 and < 9 => 0.3,
                >= 9 and < 14 => 0.5,
                >= 14 and < 18 => 0.7,
                >= 18 and < 24 => 1.0,
                _ => 0.5
            };
        }

        return energy;
    }

    public int GetMorphinSpeed(DateTime currentTime)
    {
        double energy = GetMorphinEnergy(currentTime);
        int baseDelay = Random.Shared.Next(MinMorphSpeed, MaxMorphSpeed);
        return (int)(baseDelay / energy);
    }

    public int GetMorphinInterval(DateTime currentTime)
    {
        double energy = GetMorphinEnergy(currentTime);
        int baseInterval = Random.Shared.Next(MinPatrolInterval, MaxPatrolInterval);
        return (int)(baseInterval / energy);
    }

    public static PowerRanger[] AssembleTheTeam() => new[]
    {
        Putty(),
        GreenRanger(),
        RedRanger(),
        GoldRanger(),
        BlackRanger(),
        WhiteRanger()
    };

    public static PowerRanger? MorphByCall(string name)
    {
        return name.ToLower() switch
        {
            "obvious" or "bot" or "putty" => Putty(),
            "junior" or "green" => GreenRanger(),
            "senior" or "red" => RedRanger(),
            "stressed" or "gold" => GoldRanger(),
            "nightowl" or "night" or "black" => BlackRanger(),
            "sophisticated" or "advanced" or "white" => WhiteRanger(),
            _ => null
        };
    }
}
