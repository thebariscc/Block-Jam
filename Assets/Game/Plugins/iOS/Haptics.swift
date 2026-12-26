import CoreHaptics
import UIKit

/// Called by Haptics.cs. C# can only reach C functions, so this one gets a C name.
@_cdecl("BlockJamPlayHaptic")
public func playHaptic(_ type: Int32) {
    guard let type = HapticType(rawValue: type) else { return }

    // Unity runs the game's scripts on the main thread.
    MainActor.assumeIsolated {
        HapticPlayer.shared.play(type)
    }
}

/// The same order as HapticType in Haptics.cs.
private enum HapticType: Int32 {
    case light, medium, shatter, freeze, hammer, vacuum
}

@MainActor
private final class HapticPlayer {
    static let shared = HapticPlayer()

    private let light = UIImpactFeedbackGenerator(style: .light)
    private let medium = UIImpactFeedbackGenerator(style: .medium)

    /// Nil on devices that cannot play patterns, such as the simulator.
    private lazy var engine: CHHapticEngine? = {
        guard CHHapticEngine.capabilitiesForHardware().supportsHaptics else { return nil }
        let engine = try? CHHapticEngine()
        engine?.playsHapticsOnly = true
        engine?.isAutoShutdownEnabled = true
        return engine
    }()

    func play(_ type: HapticType) {
        switch type {
        case .light:
            light.impactOccurred()
            // A block or a booster is in use now, so one of the others follows. Prepared ones answer
            // without a delay.
            medium.prepare()
            engine?.start(completionHandler: nil)
        case .medium:
            medium.impactOccurred()
        case .shatter:
            playPattern(HapticPattern.shatter)
        case .freeze:
            playPattern(HapticPattern.freeze)
        case .hammer:
            playPattern(HapticPattern.hammer)
        case .vacuum:
            playPattern(HapticPattern.vacuum)
        }
    }

    private func playPattern(_ events: [CHHapticEvent]) {
        guard let engine else { return }

        do {
            // Does nothing when it is still running since the last light tap.
            try engine.start()
            let player = try engine.makePlayer(with: CHHapticPattern(events: events, parameters: []))
            try player.start(atTime: CHHapticTimeImmediate)
        } catch {
            // The game goes on without this one.
        }
    }
}

@MainActor
private enum HapticPattern {
    /// A hard crack, then crumbs at uneven moments that get weaker and sharper.
    static let shatter = [
        tap(at: 0.00, intensity: 1.00, sharpness: 0.40),
        tap(at: 0.05, intensity: 0.85, sharpness: 0.70),
        tap(at: 0.08, intensity: 0.60, sharpness: 0.50),
        tap(at: 0.13, intensity: 0.80, sharpness: 0.75),
        tap(at: 0.17, intensity: 0.45, sharpness: 0.60),
        tap(at: 0.21, intensity: 0.60, sharpness: 0.85),
        tap(at: 0.27, intensity: 0.35, sharpness: 0.80),
        tap(at: 0.32, intensity: 0.45, sharpness: 0.95),
        tap(at: 0.40, intensity: 0.25, sharpness: 0.90),
        tap(at: 0.49, intensity: 0.20, sharpness: 1.00)
    ]

    /// Ice that spreads: crisp ticks that come faster and faster, then a last hard one.
    static let freeze = [
        tap(at: 0.00, intensity: 0.80, sharpness: 1.00),
        rumble(at: 0.02, for: 0.40, intensity: 0.25, sharpness: 0.80),
        tap(at: 0.14, intensity: 0.45, sharpness: 1.00),
        tap(at: 0.24, intensity: 0.55, sharpness: 1.00),
        tap(at: 0.31, intensity: 0.65, sharpness: 1.00),
        tap(at: 0.36, intensity: 0.75, sharpness: 1.00),
        tap(at: 0.42, intensity: 1.00, sharpness: 0.80)
    ]

    /// One dull, heavy blow and a few splinters.
    static let hammer = [
        tap(at: 0.00, intensity: 1.00, sharpness: 0.10),
        rumble(at: 0.00, for: 0.14, intensity: 1.00, sharpness: 0.10),
        tap(at: 0.16, intensity: 0.60, sharpness: 0.60),
        tap(at: 0.22, intensity: 0.40, sharpness: 0.80),
        tap(at: 0.30, intensity: 0.25, sharpness: 0.90)
    ]

    /// A pull that grows until everything is gone with a pop.
    static let vacuum = [
        rumble(at: 0.00, for: 0.08, intensity: 0.35, sharpness: 0.10),
        rumble(at: 0.08, for: 0.08, intensity: 0.55, sharpness: 0.25),
        rumble(at: 0.16, for: 0.08, intensity: 0.75, sharpness: 0.40),
        rumble(at: 0.24, for: 0.08, intensity: 1.00, sharpness: 0.55),
        tap(at: 0.34, intensity: 1.00, sharpness: 0.50)
    ]

    private static func tap(at time: TimeInterval, intensity: Float, sharpness: Float) -> CHHapticEvent {
        CHHapticEvent(
            eventType: .hapticTransient,
            parameters: parameters(intensity: intensity, sharpness: sharpness),
            relativeTime: time
        )
    }

    private static func rumble(
        at time: TimeInterval,
        for duration: TimeInterval,
        intensity: Float,
        sharpness: Float
    ) -> CHHapticEvent {
        CHHapticEvent(
            eventType: .hapticContinuous,
            parameters: parameters(intensity: intensity, sharpness: sharpness),
            relativeTime: time,
            duration: duration
        )
    }

    private static func parameters(intensity: Float, sharpness: Float) -> [CHHapticEventParameter] {
        [
            CHHapticEventParameter(parameterID: .hapticIntensity, value: intensity),
            CHHapticEventParameter(parameterID: .hapticSharpness, value: sharpness)
        ]
    }
}
