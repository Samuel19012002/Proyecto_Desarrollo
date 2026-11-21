import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { AppFooter } from './layout/app-footer/app-footer';
import { AppHeader } from './layout/app-header/app-header';
import { Notification } from './shared/ui/notification/notification';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, AppHeader, AppFooter, Notification],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {}
