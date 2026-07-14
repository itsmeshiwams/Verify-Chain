import { Component, ViewChild, OnDestroy } from '@angular/core';
import { Router, RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
import { BreakpointObserver, Breakpoints } from '@angular/cdk/layout';
import { MatSidenav, MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatTooltipModule } from '@angular/material/tooltip';
import { CommonModule } from '@angular/common';
import { Subscription } from 'rxjs';
import { map } from 'rxjs/operators';

interface MenuItem {
  label: string;
  icon: string;
  route: string;
  badge?: number | string; // optional badge (count or label)
}

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
    MatSidenavModule,
    MatToolbarModule,
    MatListModule,
    MatIconModule,
    MatButtonModule,
    MatTooltipModule
  ],
  templateUrl: './dashboard.html',
  styleUrls: ['./dashboard.css']
})
export class Dashboard implements OnDestroy {
  @ViewChild('sidenav', { static: true }) sidenav!: MatSidenav;

  // collapse state for desktop (true => collapsed mini mode)
  isCollapsed = false;

  // will hold 'side' or 'over' depending on screen size
  sidenavMode: 'side' | 'over' = 'side';
  isHandset = false;

  // typed list of menu items (badge is optional)
  menuItems: MenuItem[] = [
    { label: 'Analytics',    icon: 'analytics',       route: '/analytics' },
    { label: 'Roles',        icon: 'supervisor_account', route: '/dashboard/roles' },
    { label: 'Institution',  icon: 'domain',          route: '/dashboard/institutions' },
    { label: 'Courses',      icon: 'menu_book',       route: '/dashboard/courses' },
    { label: 'Users',     icon: 'groups',          route: '/users' },
    { label: 'Certificates', icon: 'verified',        route: '/dashboard/certificate' },

  ];

  private sub = new Subscription();

  constructor(private router: Router, private breakpoint: BreakpointObserver) {
    // Observe screen size and change sidenav mode
    const bp$ = this.breakpoint.observe([Breakpoints.Handset, Breakpoints.Small])
      .pipe(map(s => s.matches))
      .subscribe(isHandset => {
        this.isHandset = !!isHandset;
        this.sidenavMode = isHandset ? 'over' : 'side';

        // if mobile, ensure expanded and closed by default
        if (this.isHandset) {
          this.isCollapsed = false;
          this.sidenav.close();
        } else {
          // open by default on large screens
          this.sidenav.open();
        }
      });

    this.sub.add(bp$);

    // close overlay sidenav on route change (mobile)
    const nav$ = this.router.events.subscribe(() => {
      if (this.isHandset && this.sidenav && this.sidenav.mode === 'over') {
        this.sidenav.close();
      }
    });
    this.sub.add(nav$);
  }

  toggleCollapse() {
    // // only collapse on desktop (not on handset)
    // if (!this.isHandset) {
    //   this.isCollapsed = !this.isCollapsed;
    // } else {
    //   // on handset toggle opens/closes sidenav
    //   if (this.sidenav) this.sidenav.toggle();
    // }
  }

  onNav() {
    // invoked when user clicks a navigation item
    if (this.isHandset && this.sidenav.mode === 'over') {
      this.sidenav.close();
    }
  }

  logout() {
    // simple logout stub — replace with your auth logic
    localStorage.removeItem('auth_token');
    this.router.navigate(['/login']);
  }

  ngOnDestroy() {
    this.sub.unsubscribe();
  }
}
