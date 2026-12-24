#import <CoreHaptics/CoreHaptics.h>
#import <UIKit/UIKit.h>

static CHHapticEvent *CreateTap(float time, float intensity, float sharpness)
{
    CHHapticEventParameter *strength = [[CHHapticEventParameter alloc] initWithParameterID:CHHapticEventParameterIDHapticIntensity value:intensity];
    CHHapticEventParameter *edge = [[CHHapticEventParameter alloc] initWithParameterID:CHHapticEventParameterIDHapticSharpness value:sharpness];
    return [[CHHapticEvent alloc] initWithEventType:CHHapticEventTypeHapticTransient parameters:@[strength, edge] relativeTime:time];
}

// A hard crack, then crumbs at uneven moments that get weaker and sharper.
static CHHapticPattern *CreateShatterPattern()
{
    NSArray<CHHapticEvent *> *events = @[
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
    ];
    return [[CHHapticPattern alloc] initWithEvents:events parameters:@[] error:nil];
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

static void PlayShatter()
{
    static CHHapticPattern *pattern = CreateShatterPattern();
    CHHapticEngine *engine = GetEngine();

    // Does nothing when it is still running since the block was picked up.
    [engine startAndReturnError:nil];
    [[engine createPlayerWithPattern:pattern error:nil] startAtTime:CHHapticTimeImmediate error:nil];
}

// Called by Haptics.cs. The type is the index of a HapticType there.
extern "C" void BlockJamPlayHaptic(int type)
{
    static UIImpactFeedbackGenerator *light = [[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleLight];
    static UIImpactFeedbackGenerator *medium = [[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleMedium];

    switch (type)
    {
        case 0:
            [light impactOccurred];
            // One of the others follows when the block is let go. Prepared ones answer without a delay.
            [medium prepare];
            [GetEngine() startWithCompletionHandler:nil];
            break;
        case 1:
            [medium impactOccurred];
            break;
        case 2:
            PlayShatter();
            break;
    }
}
