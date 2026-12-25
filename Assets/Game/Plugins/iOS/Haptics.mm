#import <CoreHaptics/CoreHaptics.h>
#import <UIKit/UIKit.h>

static NSArray<CHHapticEventParameter *> *CreateParameters(float intensity, float sharpness)
{
    return @[
        [[CHHapticEventParameter alloc] initWithParameterID:CHHapticEventParameterIDHapticIntensity value:intensity],
        [[CHHapticEventParameter alloc] initWithParameterID:CHHapticEventParameterIDHapticSharpness value:sharpness]
    ];
}

static CHHapticEvent *CreateTap(float time, float intensity, float sharpness)
{
    return [[CHHapticEvent alloc] initWithEventType:CHHapticEventTypeHapticTransient parameters:CreateParameters(intensity, sharpness) relativeTime:time];
}

static CHHapticEvent *CreateRumble(float time, float duration, float intensity, float sharpness)
{
    return [[CHHapticEvent alloc] initWithEventType:CHHapticEventTypeHapticContinuous parameters:CreateParameters(intensity, sharpness) relativeTime:time duration:duration];
}

static CHHapticPattern *CreatePattern(NSArray<CHHapticEvent *> *events)
{
    return [[CHHapticPattern alloc] initWithEvents:events parameters:@[] error:nil];
}

// A hard crack, then crumbs at uneven moments that get weaker and sharper.
static CHHapticPattern *CreateShatterPattern()
{
    return CreatePattern(@[
        CreateTap(0.00f, 1.00f, 0.40f),
        CreateTap(0.05f, 0.85f, 0.70f),
        CreateTap(0.08f, 0.60f, 0.50f),
        CreateTap(0.13f, 0.80f, 0.75f),
        CreateTap(0.17f, 0.45f, 0.60f),
        CreateTap(0.21f, 0.60f, 0.85f),
        CreateTap(0.27f, 0.35f, 0.80f),
        CreateTap(0.32f, 0.45f, 0.95f),
        CreateTap(0.40f, 0.25f, 0.90f),
        CreateTap(0.49f, 0.20f, 1.00f)
    ]);
}

// Ice that spreads: crisp ticks that come faster and faster, then a last hard one.
static CHHapticPattern *CreateFreezePattern()
{
    return CreatePattern(@[
        CreateTap(0.00f, 0.80f, 1.00f),
        CreateRumble(0.02f, 0.40f, 0.25f, 0.80f),
        CreateTap(0.14f, 0.45f, 1.00f),
        CreateTap(0.24f, 0.55f, 1.00f),
        CreateTap(0.31f, 0.65f, 1.00f),
        CreateTap(0.36f, 0.75f, 1.00f),
        CreateTap(0.42f, 1.00f, 0.80f)
    ]);
}

// One dull, heavy blow and a few splinters.
static CHHapticPattern *CreateHammerPattern()
{
    return CreatePattern(@[
        CreateTap(0.00f, 1.00f, 0.10f),
        CreateRumble(0.00f, 0.14f, 1.00f, 0.10f),
        CreateTap(0.16f, 0.60f, 0.60f),
        CreateTap(0.22f, 0.40f, 0.80f),
        CreateTap(0.30f, 0.25f, 0.90f)
    ]);
}

// A pull that grows until everything is gone with a pop.
static CHHapticPattern *CreateVacuumPattern()
{
    return CreatePattern(@[
        CreateRumble(0.00f, 0.08f, 0.35f, 0.10f),
        CreateRumble(0.08f, 0.08f, 0.55f, 0.25f),
        CreateRumble(0.16f, 0.08f, 0.75f, 0.40f),
        CreateRumble(0.24f, 0.08f, 1.00f, 0.55f),
        CreateTap(0.34f, 1.00f, 0.50f)
    ]);
}

// Nil on devices that cannot play patterns, such as the simulator.
static CHHapticEngine *GetEngine()
{
    static CHHapticEngine *engine;
    if (engine == nil && CHHapticEngine.capabilitiesForHardware.supportsHaptics)
    {
        engine = [[CHHapticEngine alloc] initAndReturnError:nil];
        engine.playsHapticsOnly = YES;
        engine.autoShutdownEnabled = YES;
    }
    return engine;
}

static void PlayPattern(CHHapticPattern *pattern)
{
    CHHapticEngine *engine = GetEngine();

    // Does nothing when it is still running since the last light tap.
    [engine startAndReturnError:nil];
    [[engine createPlayerWithPattern:pattern error:nil] startAtTime:CHHapticTimeImmediate error:nil];
}

// Called by Haptics.cs. The type is the index of a HapticType there.
extern "C" void BlockJamPlayHaptic(int type)
{
    static UIImpactFeedbackGenerator *light = [[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleLight];
    static UIImpactFeedbackGenerator *medium = [[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleMedium];
    static NSArray<CHHapticPattern *> *patterns = @[
        CreateShatterPattern(),
        CreateFreezePattern(),
        CreateHammerPattern(),
        CreateVacuumPattern()
    ];

    switch (type)
    {
        case 0:
            [light impactOccurred];
            // A block or a booster is in use now, so one of the others follows. Prepared ones answer
            // without a delay.
            [medium prepare];
            [GetEngine() startWithCompletionHandler:nil];
            break;
        case 1:
            [medium impactOccurred];
            break;
        default:
            PlayPattern(patterns[type - 2]);
            break;
    }
}
