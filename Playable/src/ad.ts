// Everything that depends on where the ad runs.

/** The part of MRAID 3.0 that a playable needs. The SDK of the ad network provides it. */
interface Mraid {
  getState(): string;
  isViewable(): boolean;
  open(url: string): void;
  addEventListener(event: string, listener: (value?: unknown) => void): void;
}

declare global {
  interface Window {
    mraid?: Mraid;
    FbPlayableAd?: { onCTAClick(): void };
  }
}

/** Runs once the player can see the ad, and tells whenever that changes. */
export function whenVisible(start: () => void, onChange: (isVisible: boolean) => void): void {
  const { mraid } = window;
  document.addEventListener('visibilitychange', () => onChange(!document.hidden));
  if (!mraid) return start();

  let isStarted = false;
  const update = (isVisible: boolean) => {
    if (isStarted) return onChange(isVisible);
    if (!isVisible) return;
    isStarted = true;
    start();
  };
  mraid.addEventListener('viewableChange', isVisible => update(Boolean(isVisible)));
  if (mraid.getState() === 'loading') mraid.addEventListener('ready', () => update(mraid.isViewable()));
  else update(mraid.isViewable());
}

/** Leads to the store in the way the ad network wants it. Only call this for a tap of the player. */
export function openStore(url: string): void {
  if (window.mraid) window.mraid.open(url);
  else if (window.FbPlayableAd) window.FbPlayableAd.onCTAClick();
  else window.open(url, '_blank');
}

export type AdEvent = 'start' | 'first_touch' | 'level_complete' | 'win' | 'time_up' | 'cta';

/** Reports a step of the player, so that variants of the ad can be compared. */
export function track(event: AdEvent): void {
  window.dispatchEvent(new CustomEvent('playable', { detail: event }));
}
