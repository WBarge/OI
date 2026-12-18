import { Injectable, Signal, signal } from '@angular/core';

/**
 * The one place that decides "is this a phone?".
 *
 * The queries here are the same ones styles.css uses, so what the templates switch on and what the stylesheet
 * switches on always agree. Change a breakpoint in BOTH places (search for PHONE_QUERY / "767.98px").
 *
 * Why not Ionic's Platform service: Platform answers "what kind of device is this" from the user agent, and
 * `platform.is('pwa')` is also true for a desktop browser window the app was installed into. What the layout
 * actually needs is "how wide is the window right now" (it changes when a tablet rotates or a desktop window
 * is resized) and "is the primary input a finger", and the browser answers both directly, with no library.
 */

/** Phones and small portrait tablets. Keep in step with the @media rules in styles.css and the component css files. */
export const PHONE_QUERY = '(max-width: 767.98px)';

/** A finger is the main way of pointing and there is no hover: phones and tablets, not a laptop with a touch screen. */
export const TOUCH_PRIMARY_QUERY = '(pointer: coarse) and (hover: none)';

/** Running as an installed app (home-screen icon) rather than as a tab in the browser. */
export const STANDALONE_QUERY = '(display-mode: standalone)';

/** A signal that follows a media query. Where the browser has no matchMedia (tests, server) it is permanently false. */
function mediaSignal(query: string): Signal<boolean> {
  if (typeof window === 'undefined' || typeof window.matchMedia !== 'function') {
    return signal(false).asReadonly();
  }
  const list = window.matchMedia(query);
  const state = signal(list.matches);
  // this service lives as long as the page, so the listener is never removed
  list.addEventListener('change', (event) => state.set(event.matches));
  return state.asReadonly();
}

@Injectable({ providedIn: 'root' })
export class LayoutService {
  /** True on a phone-sized window. Templates use it to pick a different arrangement (cards instead of a wide table). */
  readonly isPhone = mediaSignal(PHONE_QUERY);

  /** True on a touch-first device of any size. Used to leave desktop-only features (the Product Manager link) out. */
  readonly isTouchPrimary = mediaSignal(TOUCH_PRIMARY_QUERY);

  /** True when launched from the home screen. Not used for layout; handy for diagnostics and future tweaks. */
  readonly isStandalone = mediaSignal(STANDALONE_QUERY);
}
