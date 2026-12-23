#import <UIKit/UIKit.h>

// Called by Haptics.cs. The type is the index of a HapticType there.
extern "C" void BlockJamPlayHaptic(int type)
{
    static UIImpactFeedbackGenerator *light = [[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleLight];
    static UIImpactFeedbackGenerator *medium = [[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleMedium];
    static UINotificationFeedbackGenerator *notification = [[UINotificationFeedbackGenerator alloc] init];

    switch (type)
    {
        case 0:
            [light impactOccurred];
            // One of the others follows when the block is let go. Prepared ones answer without a delay.
            [medium prepare];
            [notification prepare];
            break;
        case 1:
            [medium impactOccurred];
            break;
        case 2:
            [notification notificationOccurred:UINotificationFeedbackTypeSuccess];
            break;
    }
}
