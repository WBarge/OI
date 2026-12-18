import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { LayoutService, PHONE_QUERY, TOUCH_PRIMARY_QUERY } from './layout-service';

/** A stand-in for window.matchMedia whose answers the test controls. */
class FakeMediaQueryList {
  private listeners: Array<(e: { matches: boolean }) => void> = [];
  constructor(public matches: boolean) {}
  addEventListener(_type: 'change', listener: (e: { matches: boolean }) => void) { this.listeners.push(listener); }
  change(matches: boolean) { this.matches = matches; this.listeners.forEach(l => l({ matches })); }
}

describe('LayoutService', () => {
  afterEach(() => vi.unstubAllGlobals());

  function create(initial: Record<string, boolean>) {
    const lists = new Map<string, FakeMediaQueryList>();
    vi.stubGlobal('matchMedia', (query: string) => {
      const list = new FakeMediaQueryList(initial[query] ?? false);
      lists.set(query, list);
      return list;
    });
    const service = TestBed.inject(LayoutService);
    return { service, lists };
  }

  it('starts from what the browser says', () => {
    const { service } = create({ [PHONE_QUERY]: true, [TOUCH_PRIMARY_QUERY]: false });
    expect(service.isPhone()).toBe(true);
    expect(service.isTouchPrimary()).toBe(false);
  });

  it('follows the window as it is resized or rotated', () => {
    const { service, lists } = create({ [PHONE_QUERY]: false });
    expect(service.isPhone()).toBe(false);
    lists.get(PHONE_QUERY)!.change(true);
    expect(service.isPhone()).toBe(true);
    lists.get(PHONE_QUERY)!.change(false);
    expect(service.isPhone()).toBe(false);
  });

  it('is simply "not a phone" where the browser has no matchMedia', () => {
    vi.stubGlobal('matchMedia', undefined);
    const service = TestBed.inject(LayoutService);
    expect(service.isPhone()).toBe(false);
    expect(service.isTouchPrimary()).toBe(false);
  });
});
