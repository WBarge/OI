import { Component, computed, inject, Injector, signal,ChangeDetectionStrategy } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { SwUpdate, VersionReadyEvent } from '@angular/service-worker';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { filter, fromEvent, interval, merge } from 'rxjs';

import { MenuItem } from 'primeng/api';
import { ButtonDirective } from 'primeng/button';
import { MenubarModule} from 'primeng/menubar';
import { ToastModule } from 'primeng/toast';

import { AuthService } from '../services/auth/auth-service';
import { ConfigService } from '../services/config/config-service';
import { HubConnectionService } from '../services/signalRHub/hub-connection-service';
import { LayoutService } from '../services/layout/layout-service';


@Component({
  imports: [RouterOutlet, MenubarModule, ToastModule, ButtonDirective],
  selector: 'app-root',
  styleUrl: './app.css',
  changeDetection: ChangeDetectionStrategy.Eager,
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('orderInvoice');
  protected readonly auth = inject(AuthService);
  private readonly injector = inject(Injector);
  protected readonly layout = inject(LayoutService);

  /**
   * The Product Manager is a desktop-only application, so its menu entry is left out on touch devices (phones, tablets).
   * This used to be Ionic's platform.is('mobile') || platform.is('pwa'), but 'pwa' is also true for a desktop where the
   * app was installed from Chrome or Edge, which hid the link from desktop users who do need it.
   */
  private readonly hideProducts = computed(() => this.layout.isTouchPrimary());
  protected readonly updateReady = signal(false);

  /** The menu. The Admin entry is only there for administrators; the server and the route guard enforce it as well. */
  public readonly items = computed<MenuItem[]>(() => {


    const items: MenuItem[] = [
      {label:'Home', routerLink:'/'},
      {label:'Customers', routerLink:'/customers'},
      {label:'Reporting',
        items: [
          {label:'Customer',
            items: [
              {label:'Customer List', routerLink:'/customerListReport'},
              {label:'Customer Profitability',routerLink:'/customerProfitabilityReport'}
            ]
          },
          {label:'Order',
            items: [
              {label:'Orders by Customer List', routerLink:'/customerOrderListReport'}
            ]
          },
          {label:'Product',
            items: [
              {label:'Product List', routerLink:'/productListReport'},
              {label:'Product Profitability',routerLink:'/productProfitabilityReport'},
              {label:'Product Price Inconsistency',routerLink:'/productPriceInconsistencyReport'}
            ]
          },
          {label:'User',
            items: [
              {label:'Sales By User', routerLink:'/salesByUserReport'},
              {label:'User Order Break Down', routerLink:'/userOrderBreakDownReport'}
            ]
          },
          {label:'Report Results', routerLink:'/reportResults'}
        ]
      },
      {label:'About',routerLink:'/about'},
    ];
    if (['Admin', 'Manager'].some(r => this.auth.roles().includes(r) )) {
      // the ProductManager UI is a separate application: it opens in its own window and is already signed in
      if (!this.hideProducts()){
        items.push({label: 'Products', command: () => this.openProductManager()});
      }

      if (this.auth.roles().includes('Admin')) {
        items.push({
          label: 'Admin',
          items: [
            {label:'Hub Test',routerLink:'/admin/hubTest'},
            {label:'Users', routerLink:'/admin/users'},
            {label:'Roles', routerLink:'/admin/roles'},
            {label:'Groups', routerLink:'/admin/groups'}
          ]
        });
      }
    }
    if (this.layout.isPhone()) {
      // on a phone the bar is too narrow for the name and the Sign out button, so they move into the menu
      items.push(
        { separator: true },
        { label: `Signed in as ${this.auth.userName()}`, disabled: true },
        { label: 'Sign out', command: () => this.signOut() });
    }
    return items;
  });

  constructor() {    // injecting it is what starts it: connected to the hub while signed in, toasts for what the back end sends
    inject(HubConnectionService);
    const swUpdate = inject(SwUpdate);
    if (swUpdate.isEnabled) {   // false in dev mode, where the service worker is off
      // a new version has been downloaded; it only takes over on the next reload
      swUpdate.versionUpdates
        .pipe(
          filter((e): e is VersionReadyEvent => e.type === 'VERSION_READY'),
          takeUntilDestroyed())
        .subscribe(() => this.updateReady.set(true));

      // a phone keeps the app alive for days, so don't wait for a cold start to look for a new version:
      // check every 30 minutes and whenever the app comes back to the foreground
      merge(
        interval(30 * 60 * 1000),
        fromEvent(document, 'visibilitychange').pipe(filter(() => document.visibilityState === 'visible')))
        .pipe(takeUntilDestroyed())
        .subscribe(() => { swUpdate.checkForUpdate().catch(() => { /* offline: try again next time */ }); });
    }
  }

  protected reload(): void {
    document.location.reload();
  }

  /** noopener: the new window gets no handle back to this one. It shares the sign-in through the browser's storage, not through us. */
  private openProductManager(): void {
    window.open(this.injector.get(ConfigService).config.productUiUrl, '_blank', 'noopener');
  }

  protected signOut(): void {
    void this.auth.logout();
  }
}
