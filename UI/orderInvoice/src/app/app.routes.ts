import { Routes } from '@angular/router';
import { OrderInvoice } from '../pages/order-invoice/order-invoice';
import { About } from '../pages/about/about';
import { Home } from '../pages/home/home';
import { HubTest } from '../pages/hub-test/hub-test';
import { AdminUsers } from '../pages/admin-users/admin-users';
import { AdminRoles } from '../pages/admin-roles/admin-roles';
import { AdminGroups } from '../pages/admin-groups/admin-groups';
import { OrderSelection } from '../pages/order-selection/order-selection';
import { CustomerManager } from '../pages/customer-manager/customer-manager';
import { adminGuard, authGuard } from '../services/auth/auth-guard';
import { AuthCallback, SignedOut } from '@oi/ui-common';
import { CanceledOrderSelection } from '../pages/canceled-order-selection/canceled-order-selection';
import { ReportResults } from '../pages/report-results/report-results';
import { CustomerListReport } from '../reportInterfaces/customer-list-report/customer-list-report';
import { ProductListReport } from '../reportInterfaces/product-list-report/product-list-report';
import { CustomerOrderListReport } from '../reportInterfaces/customer-order-list-report/customer-order-list-report';
import { CustomerProfitabilityReport } from '../reportInterfaces/customer-profitability-report/customer-profitability-report';
import { ProductProfitabilityReport } from '../reportInterfaces/product-profitability-report/product-profitability-report';
import { ProductPriceInconsistencyReport } from '../reportInterfaces/product-price-inconsistency-report/product-price-inconsistency-report';
import { SalesByUserReport } from '../reportInterfaces/sales-by-user-report/sales-by-user-report';
import { UserOrderBreakDownReport } from '../reportInterfaces/user-order-break-down-report/user-order-break-down-report';

export const routes: Routes = [
  // OI.Auth sends the browser back to these two (the addresses registered for oi-ui in OI.Auth's "Clients" settings).
  // They are the only pages that do not need a signed-in user.
  { path: 'auth/callback', component: AuthCallback },
  { path: 'signed-out', component: SignedOut },
  {
    // Everything in here needs a signed-in user. A page added to this list is protected automatically.
    // canActivateChild is what re-checks on every move between pages; canActivate alone only runs on the way in.
    path: '',
    canActivate: [authGuard],
    canActivateChild: [authGuard],
    children: [
      { path: '', redirectTo: 'home', pathMatch: 'full' },
      { path:'home',component: Home},
      { path:'orderInvoice',component: OrderInvoice},
      { path:'orderInvoice/:id',component: OrderInvoice},
      { path: 'orderInvoice-view/:id',
        component: OrderInvoice,
        data: { readOnly: true }
      },
      {path:'orderSelection',component: OrderSelection},
      {path:'cancelOrderSelection',component: CanceledOrderSelection},
      {path:'customers',component: CustomerManager},
      {path:'reportResults',component: ReportResults},
      {path:'customerListReport',component: CustomerListReport},
      {path:'productListReport',component: ProductListReport},
      {path:'customerOrderListReport',component: CustomerOrderListReport},
      {path:'customerProfitabilityReport',component: CustomerProfitabilityReport},
      {path:'productProfitabilityReport',component:ProductProfitabilityReport},
      {path:'productPriceInconsistencyReport',component:ProductPriceInconsistencyReport},
      {path:'salesByUserReport',component:SalesByUserReport},
      {path:'userOrderBreakDownReport',component:UserOrderBreakDownReport},
      { path:'about',component: About},
      {
        // user, role and group management: administrators only (the server refuses everyone else as well)
        path: 'admin',
        canActivate: [adminGuard],
        canActivateChild: [adminGuard],
        children: [
          { path:'hubTest',component: HubTest},
          { path: '', redirectTo: 'users', pathMatch: 'full' },
          { path: 'users', component: AdminUsers },
          { path: 'roles', component: AdminRoles },
          { path: 'groups', component: AdminGroups },
        ]
      },
      // anything else: back to the start, which signs in first if needed
      { path: '**', redirectTo: 'home' }
    ]
  }
];
